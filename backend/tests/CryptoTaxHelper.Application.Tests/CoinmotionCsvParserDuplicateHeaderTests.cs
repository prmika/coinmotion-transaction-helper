using System.Text;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class CoinmotionCsvParserDuplicateHeaderTests
{
    [Theory]
    [InlineData("time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency,fee", "fee")]
    [InlineData("time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency, RATE ", "RATE")]
    public async Task DuplicateHeader_Throws_NamingColumn(string header, string column)
    {
        var csv = header + "\n2024-01-01T10:00:00+02:00,buy,EUR,BTC,100,0.01,10000,0,EUR,1\n";
        var act = async () => await new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(csv)));
        (await act.Should().ThrowAsync<FormatException>()).WithMessage($"*duplicate column '{column}'*");
    }
}
