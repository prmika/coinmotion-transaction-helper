using System.Globalization;
using CryptoTaxHelper.Infrastructure.Reports;
using FluentAssertions;
using Xunit;

namespace CryptoTaxHelper.Application.Tests;

// Issue #84 (needs-decision): PdfNumberFormatter and PdfReportGenerator format with the host's
// current culture. Display only; calculations are unaffected. These tests document the current
// behaviour and carry a skipped "desired" test. Do not unskip until the owner picks an option.
[Collection("CultureSensitive")]
public class PdfCultureFormattingTests
{
    private const decimal Value = 1234.5m;
    private static readonly DateTime Time = new(2025, 3, 7, 14, 5, 9);

    private static T Under<T>(string culture, Func<T> f)
    {
        var prev = CultureInfo.CurrentCulture;
        try { CultureInfo.CurrentCulture = new CultureInfo(culture); return f(); }
        finally { CultureInfo.CurrentCulture = prev; }
    }

    // Same expression as PdfReportGenerator.cs line 245 (transaction time cell).
    private static string GeneratorDate(DateTime t) => t.ToString("dd.MM.yyyy HH:mm:ss");

    [Fact]
    public void CurrentBehaviour_MoneyAndCrypto_DependOnHostCulture()
    {
        Under("en-US", () => PdfNumberFormatter.Money(Value)).Should().Be("1234.50");
        Under("fi-FI", () => PdfNumberFormatter.Money(Value)).Should().Be("1234,50");
        Under("de-DE", () => PdfNumberFormatter.Money(Value)).Should().Be("1234,50");
        Under("en-US", () => PdfNumberFormatter.Crypto(Value)).Should().Be("1234.50000000");
        Under("fi-FI", () => PdfNumberFormatter.Crypto(Value)).Should().Be("1234,50000000");
    }

    [Fact]
    public void CurrentBehaviour_DateTimeSeparator_DependsOnHostCulture()
    {
        var en = Under("en-US", () => GeneratorDate(Time));
        var fi = Under("fi-FI", () => GeneratorDate(Time));
        en.Should().Be("07.03.2025 14:05:09");
        fi.Should().NotBe(en); // ':' in the format is the culture time separator; fi-FI uses '.'
    }

    [Fact(Skip = "#84 needs owner decision: PDF output must not depend on host culture")]
    public void Desired_MoneyAndCrypto_AreIdenticalUnderAnyCulture()
    {
        Under("en-US", () => PdfNumberFormatter.Money(Value))
            .Should().Be(Under("fi-FI", () => PdfNumberFormatter.Money(Value)));
        Under("en-US", () => PdfNumberFormatter.Crypto(Value))
            .Should().Be(Under("de-DE", () => PdfNumberFormatter.Crypto(Value)));
    }

    [Fact(Skip = "#84 needs owner decision: PDF output must not depend on host culture")]
    public void Desired_DateTime_IsIdenticalUnderAnyCulture() =>
        Under("en-US", () => GeneratorDate(Time)).Should().Be(Under("fi-FI", () => GeneratorDate(Time)));
}

[CollectionDefinition("CultureSensitive", DisableParallelization = true)]
public class CultureSensitiveCollection { }
