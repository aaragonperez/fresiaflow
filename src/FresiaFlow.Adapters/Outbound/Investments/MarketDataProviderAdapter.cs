using System.Net.Http.Json;
using System.Text.Json;
using FresiaFlow.Application.Ports.Outbound.Investments;
using Microsoft.Extensions.Logging;

namespace FresiaFlow.Adapters.Outbound.Investments;

/// <summary>
/// Adaptador para obtener datos de mercado desde Alpha Vantage / Twelve Data.
/// Proporciona cotizaciones en tiempo real, datos históricos y noticias.
/// </summary>
public class MarketDataProviderAdapter : IMarketDataProvider
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private readonly ILogger<MarketDataProviderAdapter>? _logger;

    public MarketDataProviderAdapter(
        HttpClient httpClient,
        string apiKey,
        string baseUrl,
        ILogger<MarketDataProviderAdapter>? logger = null)
    {
        _httpClient = httpClient;
        _apiKey = apiKey;
        _baseUrl = baseUrl;
        _logger = logger;
    }

    public async Task<MarketQuote?> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}/query?function=GLOBAL_QUOTE&symbol={symbol}&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);

            if (json.TryGetProperty("Global Quote", out var quoteData))
            {
                return new MarketQuote(
                    Symbol: GetString(quoteData, "01. symbol") ?? symbol,
                    Name: symbol,
                    Price: GetDecimal(quoteData, "05. price"),
                    Change: GetDecimal(quoteData, "09. change"),
                    ChangePercent: ParsePercent(GetString(quoteData, "10. change percent")),
                    Volume: GetLong(quoteData, "06. volume"),
                    MarketCap: null,
                    PERatio: null,
                    DividendYield: null,
                    High52Week: GetDecimal(quoteData, "03. high"),
                    Low52Week: GetDecimal(quoteData, "04. low"),
                    Timestamp: DateTime.UtcNow);
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error obteniendo cotización para {Symbol}", symbol);
            return null;
        }
    }

    public async Task<List<MarketDataPoint>> GetHistoricalDataAsync(
        string symbol, DateTime from, DateTime to, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}/query?function=TIME_SERIES_DAILY_ADJUSTED&symbol={symbol}&outputsize=full&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            var results = new List<MarketDataPoint>();

            if (json.TryGetProperty("Time Series (Daily)", out var timeSeries))
            {
                foreach (var entry in timeSeries.EnumerateObject())
                {
                    if (DateTime.TryParse(entry.Name, out var date) && date >= from && date <= to)
                    {
                        results.Add(new MarketDataPoint(
                            Date: date,
                            Open: GetDecimal(entry.Value, "1. open"),
                            High: GetDecimal(entry.Value, "2. high"),
                            Low: GetDecimal(entry.Value, "3. low"),
                            Close: GetDecimal(entry.Value, "4. close"),
                            AdjustedClose: GetDecimal(entry.Value, "5. adjusted close"),
                            Volume: GetLong(entry.Value, "6. volume")));
                    }
                }
            }

            return results.OrderBy(r => r.Date).ToList();
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error obteniendo datos históricos para {Symbol}", symbol);
            return new List<MarketDataPoint>();
        }
    }

    public async Task<List<MarketQuote>> GetBatchQuotesAsync(
        IEnumerable<string> symbols, CancellationToken cancellationToken = default)
    {
        var results = new List<MarketQuote>();
        foreach (var symbol in symbols)
        {
            var quote = await GetQuoteAsync(symbol, cancellationToken);
            if (quote != null)
                results.Add(quote);
        }
        return results;
    }

    public async Task<List<MarketNews>> GetNewsAsync(
        string? symbol = null, int limit = 20, CancellationToken cancellationToken = default)
    {
        try
        {
            var tickers = symbol != null ? $"&tickers={symbol}" : "";
            var url = $"{_baseUrl}/query?function=NEWS_SENTIMENT{tickers}&limit={limit}&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            var results = new List<MarketNews>();

            if (json.TryGetProperty("feed", out var feed))
            {
                foreach (var item in feed.EnumerateArray().Take(limit))
                {
                    var relatedSymbols = new List<string>();
                    if (item.TryGetProperty("ticker_sentiment", out var tickers2))
                    {
                        foreach (var ticker in tickers2.EnumerateArray())
                        {
                            if (ticker.TryGetProperty("ticker", out var t))
                                relatedSymbols.Add(t.GetString() ?? "");
                        }
                    }

                    results.Add(new MarketNews(
                        Title: GetString(item, "title") ?? "",
                        Summary: GetString(item, "summary") ?? "",
                        Source: GetString(item, "source") ?? "",
                        Url: GetString(item, "url") ?? "",
                        PublishedAt: DateTime.TryParse(GetString(item, "time_published"), out var dt) ? dt : DateTime.UtcNow,
                        Sentiment: GetString(item, "overall_sentiment_label"),
                        RelatedSymbols: relatedSymbols));
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error obteniendo noticias");
            return new List<MarketNews>();
        }
    }

    public async Task<List<AssetSearchResult>> SearchAssetsAsync(
        string query, CancellationToken cancellationToken = default)
    {
        try
        {
            var url = $"{_baseUrl}/query?function=SYMBOL_SEARCH&keywords={query}&apikey={_apiKey}";
            var response = await _httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            var results = new List<AssetSearchResult>();

            if (json.TryGetProperty("bestMatches", out var matches))
            {
                foreach (var match in matches.EnumerateArray())
                {
                    results.Add(new AssetSearchResult(
                        Symbol: GetString(match, "1. symbol") ?? "",
                        Name: GetString(match, "2. name") ?? "",
                        Type: GetString(match, "3. type") ?? "Equity",
                        Exchange: GetString(match, "4. region") ?? "",
                        Currency: GetString(match, "8. currency") ?? "USD"));
                }
            }

            return results;
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error buscando activos con query '{Query}'", query);
            return new List<AssetSearchResult>();
        }
    }

    private static string? GetString(JsonElement element, string property)
    {
        return element.TryGetProperty(property, out var value) ? value.GetString() : null;
    }

    private static decimal GetDecimal(JsonElement element, string property)
    {
        if (element.TryGetProperty(property, out var value))
        {
            if (value.ValueKind == JsonValueKind.Number)
                return value.GetDecimal();
            if (decimal.TryParse(value.GetString(), System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var result))
                return result;
        }
        return 0;
    }

    private static long GetLong(JsonElement element, string property)
    {
        if (element.TryGetProperty(property, out var value))
        {
            if (value.ValueKind == JsonValueKind.Number)
                return value.GetInt64();
            if (long.TryParse(value.GetString(), out var result))
                return result;
        }
        return 0;
    }

    private static decimal ParsePercent(string? value)
    {
        if (string.IsNullOrEmpty(value)) return 0;
        value = value.TrimEnd('%');
        return decimal.TryParse(value, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var result) ? result : 0;
    }
}
