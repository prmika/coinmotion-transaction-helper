using System.Text.Json;
using CryptoTaxHelper.Application.Interfaces;

namespace CryptoTaxHelper.Infrastructure;

public sealed class FeedbackStorageOptions
{
    /// <summary>JSON-lines file the operator reads. Relative paths resolve against the app base directory.</summary>
    public string Path { get; set; } = "feedback/feedback.jsonl";
}

/// <summary>Appends one JSON line per feedback entry. Only feedback fields are written.</summary>
public sealed class FileFeedbackStore(Microsoft.Extensions.Options.IOptions<FeedbackStorageOptions> opts) : IFeedbackStore
{
    private readonly FeedbackStorageOptions options = opts.Value;
    private static readonly SemaphoreSlim Gate = new(1, 1);

    public async Task SaveAsync(FeedbackEntry entry, CancellationToken ct)
    {
        var path = Path.IsPathRooted(options.Path) ? options.Path : Path.Combine(AppContext.BaseDirectory, options.Path);
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
        var line = JsonSerializer.Serialize(entry) + "\n";
        await Gate.WaitAsync(ct);
        try { await File.AppendAllTextAsync(path, line, ct); }
        finally { Gate.Release(); }
    }
}
