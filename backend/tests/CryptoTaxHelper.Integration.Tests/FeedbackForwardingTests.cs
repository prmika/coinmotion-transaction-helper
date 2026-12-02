using System.Net;
using CryptoTaxHelper.Application.Interfaces;
using CryptoTaxHelper.Infrastructure;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace CryptoTaxHelper.Integration.Tests;

public class FeedbackForwardingTests
{
    private sealed class Inner : IFeedbackStore { public int Saved; public Task SaveAsync(FeedbackEntry e, CancellationToken ct) { Saved++; return Task.CompletedTask; } }
    private sealed class Handler(Func<HttpRequestMessage, HttpResponseMessage> f) : HttpMessageHandler
    {
        public string? Body; public int Calls;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage r, CancellationToken ct)
        { Calls++; Body = r.Content is null ? null : await r.Content.ReadAsStringAsync(ct); return f(r); }
    }
    private static WebhookFeedbackForwarder Make(Inner i, Handler h, string? url) =>
        new(i, new HttpClient(h), Options.Create(new FeedbackForwardingOptions { WebhookUrl = url }), NullLogger<WebhookFeedbackForwarder>.Instance);
    private static readonly FeedbackEntry E = new("bug", "It broke", null, "en", DateTimeOffset.UtcNow);

    [Fact]
    public async Task Forwards_OnlyFeedbackFields()
    {
        var h = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK)); var i = new Inner();
        await Make(i, h, "https://example.test/hook").SaveAsync(E, default);
        i.Saved.Should().Be(1); h.Calls.Should().Be(1);
        h.Body.Should().Contain("It broke").And.Contain("bug");
    }

    [Fact]
    public async Task NoUrl_NoForward()
    {
        var h = new Handler(_ => new HttpResponseMessage(HttpStatusCode.OK));
        await Make(new Inner(), h, null).SaveAsync(E, default);
        h.Calls.Should().Be(0);
    }

    [Fact]
    public async Task WebhookFailure_DoesNotThrow()
    {
        var h = new Handler(_ => throw new HttpRequestException("secret-detail")); var i = new Inner();
        await Make(i, h, "https://example.test/hook").SaveAsync(E, default);
        i.Saved.Should().Be(1);
    }
}
