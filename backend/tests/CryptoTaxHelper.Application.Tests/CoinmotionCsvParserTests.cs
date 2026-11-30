using System.Text;
using CryptoTaxHelper.Application.Models;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class CoinmotionCsvParserTests
{
    private const string Header = "time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency";
    private const string Buy = "2024-01-01T10:00:00+02:00,buy,EUR,BTC,10000,1,10000,0,EUR";
    private const string Sell = "2024-02-01T10:00:00+02:00,sell,BTC,EUR,6000,0.4,15000,0,EUR";

    private static Task<IReadOnlyList<NormalizedTransaction>> Parse(string csv) =>
        new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(csv)));

    [Fact]
    public async Task ShortRow_FailsWithRowNumber_AndReturnsNoTransactions()
    {
        var csv = $"{Header}\n{Buy}\n2024-02-01T10:00:00+02:00,sell,BTC,EUR,6000,0.4,15000,0\n";
        var act = () => Parse(csv);
        (await act.Should().ThrowAsync<FormatException>()).WithMessage("CSV row 3 has 8 fields; expected 9.");
    }

    [Fact]
    public async Task LongRow_Fails()
    {
        var act = () => Parse($"{Header}\n{Buy},extra\n");
        (await act.Should().ThrowAsync<FormatException>()).WithMessage("CSV row 2*");
    }

    [Fact]
    public async Task ValidRows_ParseUnchanged()
    {
        var result = await Parse($"{Header}\r\n{Buy}\r\n{Sell}\r\n\r\n");
        result.Should().HaveCount(2);
        result[0].Type.Should().Be(TransactionType.Buy);
        result[0].CryptoAmount.Should().Be(1m);
        result[0].FiatAmount.Should().Be(10000m);
        result[0].SourceRow.Should().Be(2);
        result[1].Type.Should().Be(TransactionType.Sell);
        result[1].CryptoAmount.Should().Be(0.4m);
        result[1].FiatAmount.Should().Be(6000m);
        result[1].SourceRow.Should().Be(3);
    }
}
