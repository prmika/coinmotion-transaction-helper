using System.Text;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class CoinmotionCsvParserValidationTests
{
    private const string Header = "fromCurrency,toCurrency,type,eurAmount,cryptoAmount,rate,fee,feeCurrency,time";

    private static Task<IReadOnlyList<CryptoTaxHelper.Application.Models.NormalizedTransaction>> Parse(string body)
        => new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(Header + "\n" + body)));

    [Theory]
    [InlineData("EUR,BTC,buy,-100,-0.002,50000,0,EUR,2024-01-01T10:00:00Z")]
    [InlineData("BTC,EUR,sell,-100,0.002,50000,0,EUR,2024-01-01T10:00:00Z")]
    public async Task NegativeAmounts_AreRejected_WithRowNumber(string row)
    {
        var act = () => Parse(row);
        (await act.Should().ThrowAsync<FormatException>()).WithMessage("*row 2*");
    }

    [Fact]
    public async Task NonNumericAmountOnDeposit_DoesNotFailUpload()
    {
        var result = await Parse(
            "EUR,EUR,deposit,abc,,,0,EUR,2024-01-01T09:00:00Z\n" +
            "EUR,BTC,buy,100,0.002,50000,0,EUR,2024-01-01T10:00:00Z");
        result.Should().ContainSingle().Which.SourceRow.Should().Be(3);
    }
}
