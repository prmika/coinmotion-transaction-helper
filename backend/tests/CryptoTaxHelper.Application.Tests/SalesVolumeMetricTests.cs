using CryptoTaxHelper.Application.Models;
using CryptoTaxHelper.Application.Services;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

/// <summary>
/// Investigation for issue #83 (needs-decision). The metric named "sales volume" /
/// "sales transactions" currently includes buys. These tests do NOT change behaviour.
/// </summary>
public class SalesVolumeMetricTests
{
    private static TaxReport BuyThenSell()
    {
        var txs = new List<NormalizedTransaction>
        {
            new() { Time = DateTimeOffset.Parse("2024-01-01T00:00:00+00:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy" },
            new() { Time = DateTimeOffset.Parse("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1, FiatAmount = 150, Rate = 150, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy" },
        };
        return ReportService.ProcessTransactions(txs);
    }

    // Desired behaviour (option A): only sells count. FAILS on main (actual 250 / 2).
    [Fact(Skip = "#83 needs owner decision: sales volume/transactions include buys (actual 250 / 2)")]
    public void CalculateMetrics_BuyThenSell_CountsOnlySells()
    {
        var metrics = ReportService.CalculateMetrics(BuyThenSell());

        metrics.TotalSalesVolumeEur.Should().Be(150m);
        metrics.TotalSalesTransactions.Should().Be(1);
    }

    // Documents CURRENT behaviour so the bug stays visible; update when #83 is decided.
    [Fact]
    public void CalculateMetrics_BuyThenSell_CurrentBehaviour_IncludesBuys_Issue83()
    {
        var metrics = ReportService.CalculateMetrics(BuyThenSell());

        metrics.TotalSalesVolumeEur.Should().Be(250m);   // 150 sell + 100 cost basis of sold lots
        metrics.TotalSalesTransactions.Should().Be(2);   // 1 buy + 1 sell
    }
}
