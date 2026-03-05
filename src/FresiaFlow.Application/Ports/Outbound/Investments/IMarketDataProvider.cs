using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para obtener datos de mercado en tiempo real desde proveedores externos.
/// (Alpha Vantage, Yahoo Finance, Twelve Data, etc.)
/// </summary>
public interface IMarketDataProvider
{
    Task<MarketQuote?> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default);
    Task<List<MarketDataPoint>> GetHistoricalDataAsync(string symbol, DateTime from, DateTime to, CancellationToken cancellationToken = default);
    Task<List<MarketQuote>> GetBatchQuotesAsync(IEnumerable<string> symbols, CancellationToken cancellationToken = default);
    Task<List<MarketNews>> GetNewsAsync(string? symbol = null, int limit = 20, CancellationToken cancellationToken = default);
    Task<List<AssetSearchResult>> SearchAssetsAsync(string query, CancellationToken cancellationToken = default);
}

public record MarketQuote(
    string Symbol,
    string Name,
    decimal Price,
    decimal Change,
    decimal ChangePercent,
    long Volume,
    decimal? MarketCap,
    decimal? PERatio,
    decimal? DividendYield,
    decimal High52Week,
    decimal Low52Week,
    DateTime Timestamp);

public record MarketDataPoint(
    DateTime Date,
    decimal Open,
    decimal High,
    decimal Low,
    decimal Close,
    decimal AdjustedClose,
    long Volume);

public record MarketNews(
    string Title,
    string Summary,
    string Source,
    string Url,
    DateTime PublishedAt,
    string? Sentiment,
    List<string> RelatedSymbols);

public record AssetSearchResult(
    string Symbol,
    string Name,
    string Type,
    string Exchange,
    string Currency);
