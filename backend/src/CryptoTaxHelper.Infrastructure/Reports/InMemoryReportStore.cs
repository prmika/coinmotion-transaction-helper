using System.Collections.Concurrent;
using CryptoTaxHelper.Application.Interfaces;

namespace CryptoTaxHelper.Infrastructure.Reports;

public class InMemoryReportStore : IReportStore
{
    private readonly ConcurrentDictionary<string, ReportEntry> _store = new();
    private readonly TimeProvider _time;
    private readonly TimeSpan _ttl;

    public InMemoryReportStore() : this(new ReportRetentionOptions(), TimeProvider.System) { }

    public InMemoryReportStore(ReportRetentionOptions options, TimeProvider time)
    {
        _ttl = options.Ttl;
        _time = time;
    }

    public string Store(byte[] reportData, string? ownerId)
    {
        var id = Guid.NewGuid().ToString();
        _store[id] = new ReportEntry(reportData, ownerId, _time.GetUtcNow() + _ttl);
        return id;
    }

    public byte[]? Consume(string reportId, string? ownerId)
    {
        if (!_store.TryGetValue(reportId, out var entry)) return null;
        if (entry.ExpiresAt <= _time.GetUtcNow())
        {
            RemoveEntry(reportId, entry);
            return null;
        }
        // Owned reports need the matching owner; anonymous reports are reachable by their report ID (receipt code).
        if (entry.OwnerId is not null && entry.OwnerId != ownerId) return null;
        return RemoveEntry(reportId, entry) ? entry.Data : null;
    }

    /// <summary>Deletes all expired reports; returns the number removed.</summary>
    public int RemoveExpired()
    {
        var now = _time.GetUtcNow();
        var removed = 0;
        foreach (var kv in _store)
            if (kv.Value.ExpiresAt <= now && RemoveEntry(kv.Key, kv.Value)) removed++;
        return removed;
    }

    private bool RemoveEntry(string reportId, ReportEntry entry) =>
        ((ICollection<KeyValuePair<string, ReportEntry>>)_store)
            .Remove(new KeyValuePair<string, ReportEntry>(reportId, entry));

    private sealed record ReportEntry(byte[] Data, string? OwnerId, DateTimeOffset ExpiresAt);
}
