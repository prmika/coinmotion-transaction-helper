using CryptoTaxHelper.Infrastructure.Reports;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class ReportRetentionTests
{
    private static (InMemoryReportStore, FakeTimeProvider) Create()
    {
        var t = new FakeTimeProvider();
        return (new InMemoryReportStore(new ReportRetentionOptions(), t), t);
    }

    [Fact]
    public void Report_IsAvailableBeforeTtl()
    {
        var (s, t) = Create();
        var id = s.Store([1], null);
        t.Advance(TimeSpan.FromMinutes(29));
        Assert.NotNull(s.Consume(id, null));
    }

    [Fact]
    public void ExpiredReport_ReturnsNull()
    {
        var (s, t) = Create();
        var id = s.Store([1], null);
        t.Advance(TimeSpan.FromMinutes(30));
        Assert.Null(s.Consume(id, null));
    }

    [Fact]
    public void RemoveExpired_DeletesOnlyExpired()
    {
        var (s, t) = Create();
        var old = s.Store([1], null);
        t.Advance(TimeSpan.FromMinutes(20));
        var fresh = s.Store([2], null);
        t.Advance(TimeSpan.FromMinutes(11));
        Assert.Equal(1, s.RemoveExpired());
        Assert.Null(s.Consume(old, null));
        Assert.NotNull(s.Consume(fresh, null));
        Assert.Equal(0, s.RemoveExpired());
    }
}
