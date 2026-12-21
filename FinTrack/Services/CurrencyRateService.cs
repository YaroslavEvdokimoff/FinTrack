using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FinTrack.Services;

public class CurrencyRateService
{
    private readonly HttpClient _httpClient;
    private const string DailyCbrUrl = "https://www.cbr-xml-daily.ru/daily_json.js";

    public CurrencyRateService(HttpClient httpClient)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public async Task<decimal> GetRateToRubAsync(string currencyCode, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(currencyCode))
            throw new ArgumentException("Код валюты не может быть пустым.", nameof(currencyCode));

        string code = currencyCode.Trim().ToUpperInvariant();
        if (code == "RUB")
            return 1.0m;

        using HttpResponseMessage response = await _httpClient.GetAsync(DailyCbrUrl, cancellationToken);
        response.EnsureSuccessStatusCode();

        string json = await response.Content.ReadAsStringAsync(cancellationToken);

        using JsonDocument doc = JsonDocument.Parse(json);
        if (!doc.RootElement.TryGetProperty("Valute", out JsonElement valuteNode) ||
            !valuteNode.TryGetProperty(code, out JsonElement currencyNode))
        {
            throw new KeyNotFoundException($"Валюта '{code}' не найдена в справочнике ЦБ РФ.");
        }

        decimal value = currencyNode.GetProperty("Value").GetDecimal();
        int nominal = currencyNode.GetProperty("Nominal").GetInt32();

        return value / nominal;
    }
}
