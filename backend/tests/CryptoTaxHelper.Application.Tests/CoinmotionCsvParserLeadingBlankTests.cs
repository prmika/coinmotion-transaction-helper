using System.Text;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class CoinmotionCsvParserLeadingBlankTests
{
    private const string Body =
        "time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency\r\n" +
        "2024-01-01T10:00:00+02:00,buy,EUR,BTC,100,0.01,10000,0,EUR\r\n";

    private static async Task<int> CountAsync(string csv) =>
        (await new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(csv)))).Count;

    [Theory]
    [InlineData("\r\n")]
    [InlineData("\r\n\r\n")]
    [InlineData("\n")]
    [InlineData("  \r\n")]
    public async Task LeadingBlankLines_ParseSameAsWithout(string prefix)
    {
        var baseline = await CountAsync(Body);
        baseline.Should().Be(1);
        (await CountAsync(prefix + Body)).Should().Be(baseline);
    }
}
