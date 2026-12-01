using System.Globalization;
using CryptoTaxHelper.Application.Interfaces;
using CryptoTaxHelper.Application.Models;

namespace CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;

public class CoinmotionCsvParser : IBrokerFileParser
{
    public string BrokerId => "coinmotion";
    public string[] SupportedFileExtensions => [".csv"];

    public async Task<IReadOnlyList<NormalizedTransaction>> ParseAsync(Stream fileStream, CancellationToken ct = default)
    {
        using var reader = new StreamReader(fileStream, System.Text.Encoding.UTF8);
        var content = await reader.ReadToEndAsync(ct);
        return Parse(content);
    }

    internal static IReadOnlyList<NormalizedTransaction> Parse(string csvContent)
    {
        var lines = csvContent.Split('\n')
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();
        if (lines.Length < 2)
            return [];

        var headers = ParseCsvLine(lines[0]);
        var headerIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        for (var i = 0; i < headers.Length; i++)
        {
            var name = headers[i].Trim();
            if (!headerIndex.TryAdd(name, i))
                throw new FormatException($"CSV header has duplicate column '{name}'.");
        }

        var transactions = new List<NormalizedTransaction>();

        for (var lineNum = 1; lineNum < lines.Length; lineNum++)
        {
            if (string.IsNullOrWhiteSpace(lines[lineNum]))
                continue;

            var fields = ParseCsvLine(lines[lineNum]);
            if (fields.Length != headers.Length)
                throw new FormatException($"CSV row {lineNum + 1} has {fields.Length} fields; expected {headers.Length}.");

            try
            {
                var fromCurrency = GetField(fields, headerIndex, "fromCurrency").Trim().ToUpperInvariant();
                var toCurrency = GetField(fields, headerIndex, "toCurrency").Trim().ToUpperInvariant();
                var type = GetField(fields, headerIndex, "type").Trim().ToLowerInvariant();

                if (type is "deposit" or "withdrawal")
                    continue;

                var eurAmount = ParseDecimal(GetField(fields, headerIndex, "eurAmount"));
                var rawCryptoAmount = GetField(fields, headerIndex, "cryptoAmount").Trim();
                var cryptoAmount = ParseDecimal(rawCryptoAmount);
                var rate = ParseDecimal(GetField(fields, headerIndex, "rate"));
                var fee = ParseDecimal(GetField(fields, headerIndex, "fee"));
                var feeCurrency = GetField(fields, headerIndex, "feeCurrency").Trim().ToUpperInvariant();
                var time = DateTimeOffset.Parse(GetField(fields, headerIndex, "time"), CultureInfo.InvariantCulture);

                if (eurAmount < 0 || cryptoAmount < 0)
                    throw new FormatException("Negative amount.");

                NormalizedTransaction tx;

                if (type == "account_transfer_in")
                {
                    tx = new NormalizedTransaction
                    {
                        Time = time,
                        Type = TransactionType.Buy,
                        FromCurrency = "EUR",
                        ToCurrency = toCurrency,
                        CryptoAmount = cryptoAmount,
                        FiatAmount = 0,
                        Rate = rate,
                        Fee = fee,
                        FeeCurrency = feeCurrency,
                        Source = "Coinmotion Oy",
                        SourceRow = lineNum + 1,
                        SourceCryptoAmount = rawCryptoAmount
                    };
                }
                else if (fromCurrency == "EUR" && toCurrency != "EUR")
                {
                    tx = new NormalizedTransaction
                    {
                        Time = time,
                        Type = TransactionType.Buy,
                        FromCurrency = fromCurrency,
                        ToCurrency = toCurrency,
                        CryptoAmount = cryptoAmount,
                        FiatAmount = eurAmount,
                        Rate = rate,
                        Fee = fee,
                        FeeCurrency = feeCurrency,
                        Source = "Coinmotion Oy",
                        SourceRow = lineNum + 1,
                        SourceCryptoAmount = rawCryptoAmount
                    };
                }
                else if (toCurrency == "EUR" && fromCurrency != "EUR")
                {
                    tx = new NormalizedTransaction
                    {
                        Time = time,
                        Type = TransactionType.Sell,
                        FromCurrency = fromCurrency,
                        ToCurrency = toCurrency,
                        CryptoAmount = cryptoAmount,
                        FiatAmount = eurAmount,
                        Rate = rate,
                        Fee = fee,
                        FeeCurrency = feeCurrency,
                        Source = "Coinmotion Oy",
                        SourceRow = lineNum + 1,
                        SourceCryptoAmount = rawCryptoAmount
                    };
                }
                else
                {
                    continue;
                }

                transactions.Add(tx);
            }
            catch (Exception ex)
            {
                throw new FormatException($"Error parsing CSV row {lineNum + 1}.");
            }
        }

        return transactions.OrderBy(t => t.Time).ToList();
    }

    private static string GetField(string[] fields, Dictionary<string, int> headerIndex, string columnName)
    {
        if (!headerIndex.TryGetValue(columnName, out var index))
            throw new FormatException($"Missing required column: {columnName}");
        return fields[index];
    }

    private static decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return 0m;
        return decimal.Parse(value, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture);
    }

    private static string[] ParseCsvLine(string line)
    {
        var fields = new List<string>();
        var current = "";
        var inQuotes = false;

        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                fields.Add(current);
                current = "";
            }
            else if (c == '\r')
            {
                continue;
            }
            else
            {
                current += c;
            }
        }

        fields.Add(current);
        return fields.ToArray();
    }
}
