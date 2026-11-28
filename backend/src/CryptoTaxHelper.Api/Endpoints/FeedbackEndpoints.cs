using CryptoTaxHelper.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CryptoTaxHelper.Api.Endpoints;

public sealed record FeedbackRequest(string? Category, string? Message, string? Email, string? Language);

public static class FeedbackEndpoints
{
    public const string RateLimitPolicy = "feedback";
    public const int MaxMessageLength = 2000;
    public const int MinMessageLength = 5;
    public const int MaxEmailLength = 254;
    private static readonly HashSet<string> Categories = ["bug", "feature", "general"];

    public static void MapFeedbackEndpoints(this WebApplication app)
    {
        // Anonymous by design: no account needed.
        app.MapPost("/feedback", Submit).RequireRateLimiting(RateLimitPolicy);
    }

    private static async Task<IResult> Submit(
        [FromBody] FeedbackRequest? body,
        IFeedbackStore store,
        TimeProvider clock,
        ILoggerFactory loggerFactory,
        CancellationToken ct)
    {
        var category = body?.Category?.Trim().ToLowerInvariant();
        var message = body?.Message?.Trim();
        var email = string.IsNullOrWhiteSpace(body?.Email) ? null : body!.Email!.Trim();

        if (category is null || !Categories.Contains(category))
            return Invalid("invalid_category", "Category must be bug, feature or general.");
        if (string.IsNullOrEmpty(message) || message.Length < MinMessageLength)
            return Invalid("message_required", "Message is required.");
        if (message.Length > MaxMessageLength)
            return Invalid("message_too_long", $"Message must be at most {MaxMessageLength} characters.");
        if (LooksLikeTransactionData(message))
            return Invalid("financial_data_not_allowed", "Do not include CSV content or transaction data in feedback.");
        if (email is not null && (email.Length > MaxEmailLength || !IsPlausibleEmail(email)))
            return Invalid("invalid_email", "Email address is not valid.");

        var language = body?.Language is "fi" or "en" ? body.Language : null;
        try
        {
            await store.SaveAsync(new FeedbackEntry(category, message, email, language, clock.GetUtcNow()), ct);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Log only the exception type; never the message content or paths.
            loggerFactory.CreateLogger("FeedbackEndpoints").LogError("Feedback could not be stored ({ExceptionType}).", ex.GetType().Name);
            return Results.Json(new { code = "feedback_unavailable", detail = "Feedback could not be saved. Try again later." }, statusCode: 503);
        }
        return Results.Accepted();
    }

    private static IResult Invalid(string code, string detail) => Results.BadRequest(new { code, detail });

    private static bool IsPlausibleEmail(string email)
    {
        var at = email.IndexOf('@');
        return at > 0 && at == email.LastIndexOf('@') && email.IndexOf('.', at) > at + 1
            && !email.EndsWith('.') && !email.Any(char.IsWhiteSpace);
    }

    // Heuristic guard: reject pasted CSV rows (3+ lines with 4+ commas/semicolons/tabs each).
    private static bool LooksLikeTransactionData(string message) =>
        message.Split('\n').Count(l => l.Count(c => c is ',' or ';' or '\t') >= 4) >= 3;
}
