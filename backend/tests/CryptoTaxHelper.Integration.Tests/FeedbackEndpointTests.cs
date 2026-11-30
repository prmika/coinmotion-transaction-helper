using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace CryptoTaxHelper.Integration.Tests;

public class FeedbackEndpointTests : IDisposable
{
    private readonly string _dir = Path.Combine(Path.GetTempPath(), "fb-" + Guid.NewGuid());

    private HttpClient Client(int permits = 100)
    {
        var f = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            b.ConfigureAppConfiguration((_, c) => c.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Feedback:Path"] = Path.Combine(_dir, "fb.jsonl"),
                ["HttpLimits:RateLimits:Feedback:PermitLimit"] = permits.ToString(),
            })));
        return f.CreateClient();
    }

    private string[] Lines() => File.Exists(Path.Combine(_dir, "fb.jsonl")) ? File.ReadAllLines(Path.Combine(_dir, "fb.jsonl")) : [];

    [Fact]
    public async Task Valid_Anonymous_IsStored()
    {
        var r = await Client().PostAsJsonAsync("/feedback", new { category = "bug", message = "Button does not work", email = "a@b.fi", language = "fi" });
        r.StatusCode.Should().Be(HttpStatusCode.Accepted);
        var lines = Lines();
        lines.Should().HaveCount(1);
        lines[0].Should().Contain("Button does not work").And.Contain("\"Category\":\"bug\"");
    }

    [Theory]
    [InlineData("other", "hello there")]
    [InlineData("bug", "")]
    [InlineData("bug", "hi")]
    public async Task Invalid_Rejected_NothingStored(string category, string message)
    {
        var r = await Client().PostAsJsonAsync("/feedback", new { category, message });
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        Lines().Should().BeEmpty();
    }

    [Fact]
    public async Task TooLong_Rejected() =>
        (await Client().PostAsJsonAsync("/feedback", new { category = "general", message = new string('x', 2001) }))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

    [Fact]
    public async Task InvalidEmail_Rejected() =>
        (await Client().PostAsJsonAsync("/feedback", new { category = "general", message = "hello there", email = "nope" }))
            .StatusCode.Should().Be(HttpStatusCode.BadRequest);

    [Fact]
    public async Task PastedCsv_Rejected_NothingStored()
    {
        var csv = "time,type,from,to,eur,crypto\n2024-01-01,buy,EUR,BTC,10000,1.0\n2024-02-01,sell,BTC,EUR,15000,1.0\n";
        var r = await Client().PostAsJsonAsync("/feedback", new { category = "bug", message = csv });
        r.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await r.Content.ReadAsStringAsync()).Should().Contain("financial_data_not_allowed").And.NotContain("10000");
        Lines().Should().BeEmpty();
    }

    [Fact]
    public async Task RateLimited_After_Limit()
    {
        var c = Client(permits: 2);
        for (var i = 0; i < 2; i++)
            (await c.PostAsJsonAsync("/feedback", new { category = "general", message = "hello there" })).StatusCode.Should().Be(HttpStatusCode.Accepted);
        (await c.PostAsJsonAsync("/feedback", new { category = "general", message = "hello there" })).StatusCode.Should().Be(HttpStatusCode.TooManyRequests);
    }

    public void Dispose() { if (Directory.Exists(_dir)) Directory.Delete(_dir, true); }
}
