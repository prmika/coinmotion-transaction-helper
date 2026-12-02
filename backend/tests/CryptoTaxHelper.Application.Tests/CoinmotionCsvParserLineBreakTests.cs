using System.Text;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

public class CoinmotionCsvParserLineBreakTests
{
    private const string Header = "time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency,note";
    private const string Row1 = "2024-01-01T10:00:00+02:00,buy,EUR,BTC,100,0.01,10000,0,EUR,";
    private const string Row2 = "2024-01-02T10:00:00+02:00,sell,BTC,EUR,110,0.01,11000,0,EUR,";

    private static async Task<IReadOnlyList<CryptoTaxHelper.Application.Models.NormalizedTransaction>> ParseAsync(string csv) =>
        await new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(csv)));

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public async Task QuotedFieldWithNewline_IsOneField(string nl)
    {
        var csv = Header + nl + "2024-01-01T10:00:00+02:00,buy,EUR,BTC,100,0.01,10000,0,EUR,\"line1" + nl + "line2\"" + nl + Row2 + nl;
        var txs = await ParseAsync(csv);
        txs.Should().HaveCount(2);
        txs[1].SourceRow.Should().Be(3);
    }

    [Fact]
    public async Task CrOnlyFile_ParsesSameAsLfFile()
    {
        var lf = await ParseAsync(Header + "\n" + Row1 + "\n" + Row2 + "\n");
        var cr = await ParseAsync(Header + "\r" + Row1 + "\r" + Row2 + "\r");
        lf.Should().HaveCount(2);
        cr.Should().BeEquivalentTo(lf, o => o.WithStrictOrdering());
    }
}
