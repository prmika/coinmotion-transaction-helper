using System.Text;
using CryptoTaxHelper.Application.Models;
using CryptoTaxHelper.Application.Services;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

/// <summary>
/// Issue #81 (needs-decision): account_transfer_in is parsed as a Buy with FiatAmount = 0.
/// Investigation only. The characterization test pins CURRENT behaviour; the skipped test
/// states the desired outcome once the owner picks an option. Do not change either without
/// the owner decision on #81.
/// </summary>
public class AccountTransferInIssue81Tests
{
    private const string Header = "fromCurrency,toCurrency,type,eurAmount,cryptoAmount,rate,fee,feeCurrency,time";
    private const string TransferInRow = "EUR,BTC,account_transfer_in,0,1.0,0,0,EUR,2023-01-01T10:00:00Z";
    private const string SellRow = "BTC,EUR,sell,30000,1.0,30000,0,EUR,2024-06-01T10:00:00Z";

    private static Task<IReadOnlyList<NormalizedTransaction>> Parse(params string[] rows)
        => new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(Header + "\n" + string.Join("\n", rows))));

    // Documents current behaviour (passes on main).
    [Fact]
    public async Task Current_TransferIn_BecomesBuyWithZeroFiat_AndGainUsesOnlyDeemedCost()
    {
        var txs = await Parse(TransferInRow, SellRow);

        var transfer = txs.Single(t => t.SourceRow == 2);
        transfer.Type.Should().Be(TransactionType.Buy);
        transfer.FiatAmount.Should().Be(0m);

        var report = ReportService.ProcessTransactions(txs);
        report.ValidationStatus.Should().NotBe("blocked");
        var year = report.Currencies["BTC"].Years["2024"];
        // Zero basis -> only the 20% deemed acquisition cost applies: 30000 - 6000 = 24000 taxable gain.
        year.Total.Should().Be(24000m);
        year.TotalBuyVolume.Should().Be(6000m); // deemed cost, not real basis
    }

    // Fails on main. Desired outcome under ANY of the options: a transfer-in must not silently
    // become a zero-cost Buy that flows into the gain calculation.
    [Fact(Skip = "Issue #81: needs owner decision; fails on main (transfer-in becomes Buy with zero FiatAmount)")]
    public async Task Desired_TransferIn_IsNotSilentZeroCostBuy()
    {
        var txs = await Parse(TransferInRow);

        txs.Should().NotContain(t => t.Type == TransactionType.Buy && t.FiatAmount == 0m);
    }
}
