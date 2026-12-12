using CryptoTaxHelper.Application.Interfaces;
using CryptoTaxHelper.Application.Models;
using CryptoTaxHelper.Application.Services;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using CryptoTaxHelper.Infrastructure.Reports;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class ReportServiceTests
{
    private static DateTimeOffset Ts(string iso) => DateTimeOffset.Parse(iso);

    private static ReportService CreateService()
    {
        var parsers = new IBrokerFileParser[] { new CoinmotionCsvParser() };
        var reportGenerator = Substitute.For<IReportGenerator>();
        reportGenerator.GeneratePdfZipAsync(Arg.Any<TaxReport>(), Arg.Any<CancellationToken>())
            .Returns(Task.FromResult(Array.Empty<byte>()));
        var reportStore = new InMemoryReportStore();
        return new ReportService(parsers, reportGenerator, reportStore);
    }

    [Fact]
    public void ProcessTransactions_FifoPerCurrency_CalculatesCorrectly()
    {
        var service = CreateService();
        var transactions = new List<NormalizedTransaction>
        {
            new()
            {
                Time = Ts("2024-01-01T10:00:00+02:00"), Type = TransactionType.Buy,
                FromCurrency = "EUR", ToCurrency = "BTC",
                CryptoAmount = 1.0m, FiatAmount = 10000.0m, Rate = 10000.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2024-02-01T10:00:00+02:00"), Type = TransactionType.Sell,
                FromCurrency = "BTC", ToCurrency = "EUR",
                CryptoAmount = 0.4m, FiatAmount = 6000.0m, Rate = 15000.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2024-01-10T10:00:00+02:00"), Type = TransactionType.Buy,
                FromCurrency = "EUR", ToCurrency = "ETH",
                CryptoAmount = 2.0m, FiatAmount = 2000.0m, Rate = 1000.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2024-03-01T10:00:00+02:00"), Type = TransactionType.Sell,
                FromCurrency = "ETH", ToCurrency = "EUR",
                CryptoAmount = 1.0m, FiatAmount = 1500.0m, Rate = 1500.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
        };

        var report = ReportService.ProcessTransactions(transactions);

        report.Currencies.Should().ContainKey("BTC");
        report.Currencies.Should().ContainKey("ETH");

        var btc2024 = report.Currencies["BTC"].Years["2024"];
        btc2024.Wins.Should().Be(2000.0m);
        btc2024.Losses.Should().Be(0);
        btc2024.Total.Should().Be(2000.0m);

        var eth2024 = report.Currencies["ETH"].Years["2024"];
        eth2024.Wins.Should().Be(500.0m);
        eth2024.Losses.Should().Be(0);
        eth2024.Total.Should().Be(500.0m);

        var btcSell = report.Currencies["BTC"].Transactions
            .First(t => t.Type == TransactionType.Sell);
        btcSell.RemainingQuantity.Should().Be(0.6m);
        btcSell.CostBasisMethod.Should().Be("fifo");

        var ethSell = report.Currencies["ETH"].Transactions
            .First(t => t.Type == TransactionType.Sell);
        ethSell.RemainingQuantity.Should().Be(1.0m);
        ethSell.CostBasisMethod.Should().Be("fifo");
    }

    [Fact]
    public void ProcessTransactions_SmallRounding_DoesNotThrow()
    {
        var service = CreateService();
        var transactions = new List<NormalizedTransaction>
        {
            new()
            {
                Time = Ts("2024-01-01T10:00:00+02:00"), Type = TransactionType.Buy,
                FromCurrency = "EUR", ToCurrency = "XRP",
                CryptoAmount = 0.27622000m, FiatAmount = 0.27622000m, Rate = 1.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2024-01-02T10:00:00+02:00"), Type = TransactionType.Sell,
                FromCurrency = "XRP", ToCurrency = "EUR",
                CryptoAmount = 0.27622000000001m, FiatAmount = 0.27622000000001m, Rate = 1.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
        };

        var report = ReportService.ProcessTransactions(transactions);

        report.Currencies.Should().ContainKey("XRP");
    }

    [Fact]
    public void ProcessTransactions_SplitSell_UsesAssumptionThenFifo()
    {
        var service = CreateService();
        var transactions = new List<NormalizedTransaction>
        {
            new()
            {
                Time = Ts("2010-01-01T10:00:00+02:00"), Type = TransactionType.Buy,
                FromCurrency = "EUR", ToCurrency = "BTC",
                CryptoAmount = 1.0m, FiatAmount = 1.0m, Rate = 1.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2022-01-01T10:00:00+02:00"), Type = TransactionType.Buy,
                FromCurrency = "EUR", ToCurrency = "BTC",
                CryptoAmount = 1.0m, FiatAmount = 4.0m, Rate = 4.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
            new()
            {
                Time = Ts("2024-12-01T10:00:00+02:00"), Type = TransactionType.Sell,
                FromCurrency = "BTC", ToCurrency = "EUR",
                CryptoAmount = 2.0m, FiatAmount = 20.0m, Rate = 10.0m,
                Fee = 0.0m, FeeCurrency = "EUR", Source = "Coinmotion Oy"
            },
        };

        var report = ReportService.ProcessTransactions(transactions);

        var sellTxs = report.Currencies["BTC"].Transactions
            .Where(t => t.Type == TransactionType.Sell).ToList();

        sellTxs.Should().HaveCount(2);

        var sell1 = sellTxs[0];
        sell1.CryptoAmount.Should().Be(1.0m);
        sell1.CostBasisMethod.Should().Be("assumption");
        sell1.CostBasisUsed.Should().Be(4.0m); // 0.4m * 10 = 4.0m

        var sell2 = sellTxs[1];
        sell2.CryptoAmount.Should().Be(1.0m);
        sell2.CostBasisMethod.Should().Be("fifo");
        sell2.CostBasisUsed.Should().Be(4.0m); // actual cost = 4.0m > assumed 0.2m*10=2.0m
    }

    [Fact]
    public void FilterByYear_ReturnsOnlyMatchingYear()
    {
        var service = CreateService();
        var report = new TaxReport
        {
            Currencies = new Dictionary<string, CurrencyReport>
            {
                ["BTC"] = new CurrencyReport
                {
                    Years = new Dictionary<string, YearSummary>
                    {
                        ["2023"] = new YearSummary { Period = "1.1.2023-31.12.2023", Wins = 100, Total = 100 },
                        ["2024"] = new YearSummary { Period = "1.1.2024-31.12.2024", Wins = 500, Total = 500 }
                    },
                    Transactions = new List<ProcessedTransaction>()
                }
            }
        };

        var filtered = ReportService.FilterByYear(report, 2024);

        filtered.Currencies["BTC"].Years.Should().ContainKey("2024");
        filtered.Currencies["BTC"].Years.Should().NotContainKey("2023");
    }

    [Fact]
    public void CalculateMetrics_SumsCorrectly()
    {
        var service = CreateService();
        var report = new TaxReport
        {
            Currencies = new Dictionary<string, CurrencyReport>
            {
                ["BTC"] = new CurrencyReport
                {
                    Years = new Dictionary<string, YearSummary>
                    {
                        ["2024"] = new YearSummary { Period = "1.1.2024-31.12.2024", Wins = 2000, Losses = 500, Total = 1500, TotalBuyVolume = 10000, TotalSellVolume = 7500 }
                    },
                    Transactions = new List<ProcessedTransaction>
                    {
                        new() { Time = DateTimeOffset.Now, Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, EurAmount = 10000, Rate = 10000, Fee = 0, FeeCurrency = "EUR", Source = "Test" },
                        new() { Time = DateTimeOffset.Now, Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 0.5m, EurAmount = 7500, Rate = 15000, Fee = 0, FeeCurrency = "EUR", Source = "Test" },
                    }
                }
            }
        };

        var metrics = ReportService.CalculateMetrics(report);

        metrics.TotalSalesTransactions.Should().Be(2);
        metrics.TotalSalesVolumeEur.Should().Be(17500);
        metrics.TotalProfitLossEur.Should().Be(1500);
    }

    [Fact]
    public void ProcessTransactions_ExactMatch_IsComplete()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T00:00:00+00:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 2, SourceCryptoAmount = "1.0000000000000m" },
            new() { Time = Ts("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1, FiatAmount = 120, Rate = 120, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 3, SourceCryptoAmount = "1.0000000000000m" }
        };
        var report = ReportService.ProcessTransactions(transactions);
        report.ValidationStatus.Should().Be("complete");
        report.InventoryDeficits.Should().BeEmpty();
    }

    [Fact]
    public void ProcessTransactions_DeficitAtTolerance_IsNotBlocked()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T00:00:00+00:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceCryptoAmount = "1" },
            new() { Time = Ts("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1.0000000000001m, FiatAmount = 120, Rate = 120, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceCryptoAmount = "1.0000000000001m" }
        };
        ReportService.ProcessTransactions(transactions).InventoryDeficits.Should().BeEmpty();
    }

    [Fact]
    public void ProcessTransactions_DeficitAboveTolerance_IsBlockedWithSourceContext()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T00:00:00+00:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 2, SourceCryptoAmount = "1" },
            new() { Time = Ts("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1.00000002m, FiatAmount = 120, Rate = 120, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 8, SourceCryptoAmount = "1.00000002m" }
        };
        var report = ReportService.ProcessTransactions(transactions);
        var deficit = report.InventoryDeficits.Single();
        report.ValidationStatus.Should().Be("blocked");
        report.Currencies.Should().BeEmpty();
        deficit.Asset.Should().Be("BTC");
        deficit.AvailableQuantity.Should().Be(1);
        deficit.RequestedQuantity.Should().Be(1.00000002m);
        deficit.Difference.Should().Be(0.00000002m);
        deficit.SourceRow.Should().Be(8);
    }

    [Fact]
    public void ProcessTransactions_MultipleAssets_ReportsEachDeficitWithoutSyntheticRows()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 2, FiatAmount = 100, Rate = 50, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 2, SourceCryptoAmount = "2" },
            new() { Time = Ts("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "ETH", ToCurrency = "EUR", CryptoAmount = 3, FiatAmount = 100, Rate = 33, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 3, SourceCryptoAmount = "3" }
        };
        var report = ReportService.ProcessTransactions(transactions);
        report.InventoryDeficits.Select(d => d.Asset).Should().BeEquivalentTo("BTC", "ETH");
        report.InventoryDeficits.Should().OnlyContain(d => d.AvailableQuantity == 0);
    }

    [Fact]
    public void ProcessTransactions_FeesAreStatedSeparately_NotInCostBasisOrProceeds()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T10:00:00+02:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 80, Rate = 80, Fee = 10, FeeCurrency = "EUR", Source = "Test" },
            new() { Time = Ts("2024-02-01T10:00:00+02:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 5, FeeCurrency = "EUR", Source = "Test" }
        };
        var report = ReportService.ProcessTransactions(transactions);
        var sell = report.Currencies["BTC"].Transactions.Single(t => t.Type == TransactionType.Sell);
        sell.CostBasis.Should().Be(80);          // buy fee 10 not added
        sell.EurAmount.Should().Be(100);          // sell fee 5 not deducted
        sell.ProfitLoss.Should().Be(20);          // 100 - 80
        var y = report.Currencies["BTC"].Years["2024"];
        y.Total.Should().Be(20);
        y.BuyFees.Should().Be(10);
        y.SellFees.Should().Be(5);
    }

    [Fact]
    public async Task Pdf_TextLayer_StatesBuyAndSellFees()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T10:00:00+02:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 80, Rate = 80, Fee = 12.34m, FeeCurrency = "EUR", Source = "Test" },
            new() { Time = Ts("2024-02-01T10:00:00+02:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 5.67m, FeeCurrency = "EUR", Source = "Test" }
        };
        var report = ReportService.ProcessTransactions(transactions);
        QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;
        // The generator formats numbers with the current culture; pin it so the test is host-independent.
        var previousCulture = System.Globalization.CultureInfo.CurrentCulture;
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        byte[] zip;
        try { zip = await new CryptoTaxHelper.Infrastructure.Reports.PdfReportGenerator().GeneratePdfZipAsync(report); }
        finally { System.Globalization.CultureInfo.CurrentCulture = previousCulture; }

        using var archive = new System.IO.Compression.ZipArchive(new MemoryStream(zip));
        using var pdfStream = archive.GetEntry("BTC_report.pdf")!.Open();
        var ms = new MemoryStream();
        pdfStream.CopyTo(ms);
        using var doc = UglyToad.PdfPig.PdfDocument.Open(ms.ToArray());
        var text = string.Join(" ", doc.GetPages().SelectMany(p => p.GetWords()).Select(w => w.Text));

        text.Should().Contain("Buy Fees (EUR)").And.Contain("Sell Fees (EUR)");
        text.Should().Contain("80.00 100.00 12.34 5.67");   // buy vol, sell vol, buy fees, sell fees
        // gain 100 - 80 = 20: fees not folded into cost basis or proceeds
        text.Should().NotContain("92.34").And.NotContain("94.33").And.NotContain("14.33");
    }

    [Fact]
    public void ProcessTransactions_RejectsNegativeFinancialInput()
    {
        var transactions = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T10:00:00+02:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = -1m, FiatAmount = 80, Rate = 80, Fee = 0, FeeCurrency = "EUR", Source = "Test" }
        };
        var act = () => ReportService.ProcessTransactions(transactions);
        act.Should().Throw<ArgumentException>();
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ProcessTransactions_SellWithNonPositiveCrypto_ThrowsWithRowNumber(int amount)
    {
        var txs = new List<NormalizedTransaction>
        {
            new() { Time = Ts("2024-01-01T00:00:00+00:00"), Type = TransactionType.Buy, FromCurrency = "EUR", ToCurrency = "BTC", CryptoAmount = 1, FiatAmount = 100, Rate = 100, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 2, SourceCryptoAmount = "1" },
            new() { Time = Ts("2024-01-02T00:00:00+00:00"), Type = TransactionType.Sell, FromCurrency = "BTC", ToCurrency = "EUR", CryptoAmount = amount, FiatAmount = 50, Rate = 50, Fee = 0, FeeCurrency = "EUR", Source = "Coinmotion Oy", SourceRow = 7, SourceCryptoAmount = amount.ToString() }
        };
        var act = () => ReportService.ProcessTransactions(txs);
        act.Should().Throw<ArgumentException>().WithMessage("Row 7:*");
    }
}
