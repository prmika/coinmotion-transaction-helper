using System.Collections.Concurrent;
using CryptoTaxHelper.Application.Interfaces;

namespace CryptoTaxHelper.Infrastructure.Reports;

public class InMemoryReportStore : IReportStore
{
    private readonly ConcurrentDictionary<string, (byte[] Data, DateTimeOffset ExpiresAt)> _store = new();
    private readonly TimeProvider _time;
    private readonly TimeSpan _ttl;

    public InMemoryReportStore() : this(new ReportRetentionOptions(), TimeProvider.System) { }

    public InMemoryReportStore(ReportRetentionOptions options, TimeProvider time)
    {
        _ttl = options.Ttl;
        _time = time;
    }

    public string Store(byte[] reportData)
    {
        var id = Guid.NewGuid().ToString();
        _store[id] = (reportData, _time.GetUtcNow() + _ttl);
        return id;
    }

    public byte[]? Retrieve(string reportId)
    {
        if (!_store.TryGetValue(reportId, out var entry)) return null;
        if (entry.ExpiresAt <= _time.GetUtcNow())
        {
            _store.TryRemove(reportId, out _);
            return null;
        }
        return entry.Data;
    }

    public bool Remove(string reportId) => _store.TryRemove(reportId, out _);

    /// <summary>Deletes all expired reports; returns the number removed.</summary>
    public int RemoveExpired()
    {
        var now = _time.GetUtcNow();
        var removed = 0;
        foreach (var kv in _store)
            if (kv.Value.ExpiresAt <= now && _store.TryRemove(kv.Key, out _)) removed++;
        return removed;
    }
}
