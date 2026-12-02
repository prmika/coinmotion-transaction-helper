using System.Net.Http.Json;
using CryptoTaxHelper.Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace CryptoTaxHelper.Infrastructure;

public sealed class FeedbackForwardingOptions
{
    /// <summary>Optional operator webhook (e.g. chat/ntfy/email-bridge). Empty = no forwarding, file only.</summary>
    public string? WebhookUrl { get; set; }
}

/// <summary>
/// Stores feedback via the inner store, then best-effort forwards it to the operator webhook.
/// Only category, message, language and the optional contact email are sent; never uploads or report data.
/// Forward failures never fail the request; only the exception type is logged.
/// </summary>
public sealed class WebhookFeedbackForwarder(
    IFeedbackStore inner, HttpClient http, IOptions<FeedbackForwardingOptions> opts,
    ILogger<WebhookFeedbackForwarder> log) : IFeedbackStore
{
    public async Task SaveAsync(FeedbackEntry entry, CancellationToken ct)
    {
        await inner.SaveAsync(entry, ct);
        var url = opts.Value.WebhookUrl;
        if (string.IsNullOrWhiteSpace(url)) return;
        try
        {
            using var res = await http.PostAsJsonAsync(url, entry, ct);
            if (!res.IsSuccessStatusCode) log.LogWarning("Feedback webhook returned {Status}", (int)res.StatusCode);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            log.LogWarning("Feedback webhook failed: {Type}", ex.GetType().Name);
        }
    }
}
