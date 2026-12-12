using System.Text;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

// Issue #80 (needs-decision): offset-less "time" values are parsed with DateTimeOffset.Parse,
// i.e. in the HOST timezone. These tests document that; they do not change behaviour.
// Run the repro under different hosts:  TZ=America/Los_Angeles dotnet test ... / TZ=Europe/Helsinki dotnet test ...
public class CoinmotionCsvParserOffsetlessTimeTests
{
    private const string Header = "time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency";
    private const string OffsetlessRow = "2024-12-31T23:30:00,buy,EUR,BTC,100,0.01,10000,0,EUR";

    private static async Task<DateTimeOffset> ParseTime(string row)
    {
        var csv = Header + "\n" + row + "\n";
        var result = await new CoinmotionCsvParser().ParseAsync(new MemoryStream(Encoding.UTF8.GetBytes(csv)));
        return result.Single().Time;
    }

    // Characterization (runs in CI): current behaviour = host-local offset. Passes under any TZ.
    [Fact]
    public async Task OffsetlessTimestamp_CurrentBehaviour_UsesHostLocalOffset()
    {
        var time = await ParseTime(OffsetlessRow);
        var wall = new DateTime(2024, 12, 31, 23, 30, 0, DateTimeKind.Unspecified);
        time.DateTime.Should().Be(wall);
        time.Offset.Should().Be(TimeZoneInfo.Local.GetUtcOffset(wall));
    }

    // Repro (skipped so CI stays green). Remove Skip and run with TZ=America/Los_Angeles: FAILS on main.
    // Under TZ=Europe/Helsinki it passes, which is the host-dependence the issue describes.
    [Fact(Skip = "Issue #80: offset-less timestamps depend on host timezone; owner decision pending")]
    public async Task OffsetlessTimestamp_ShouldBeHostTimezoneIndependent()
    {
        var time = await ParseTime(OffsetlessRow);
        var helsinki = TimeZoneInfo.FindSystemTimeZoneById("Europe/Helsinki");

        // Same input must yield the same instant and the same Finnish tax year on every host.
        time.UtcDateTime.Should().Be(new DateTime(2024, 12, 31, 21, 30, 0, DateTimeKind.Utc));
        TimeZoneInfo.ConvertTime(time, helsinki).Year.Should().Be(2024);
    }
}
