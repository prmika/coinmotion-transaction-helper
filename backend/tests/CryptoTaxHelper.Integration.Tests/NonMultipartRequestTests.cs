using System.Net;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace CryptoTaxHelper.Integration.Tests;

public class NonMultipartRequestTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public NonMultipartRequestTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Theory]
    [InlineData("application/json")]
    [InlineData("text/plain")]
    public async Task NonMultipartBody_Returns400WithStableCodeAndNoExceptionText(string contentType)
    {
        using var content = new StringContent("{\"a\":1}", Encoding.UTF8, contentType);

        var response = await _client.PostAsync("/report/generate", content);
        var raw = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        JsonDocument.Parse(raw).RootElement.GetProperty("code").GetString().Should().Be("invalid_content_type");
        raw.Should().NotContain("Exception").And.NotContain("   at ");
    }

    [Fact]
    public async Task MissingContentType_Returns400()
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, "/report/generate");
        var response = await _client.SendAsync(req);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
