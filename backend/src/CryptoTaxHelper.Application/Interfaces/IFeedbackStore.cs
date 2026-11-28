namespace CryptoTaxHelper.Application.Interfaces;

public sealed record FeedbackEntry(string Category, string Message, string? Email, string? Language, DateTimeOffset ReceivedAt);

/// <summary>Persists anonymous user feedback for the operator.</summary>
public interface IFeedbackStore
{
    Task SaveAsync(FeedbackEntry entry, CancellationToken ct);
}
