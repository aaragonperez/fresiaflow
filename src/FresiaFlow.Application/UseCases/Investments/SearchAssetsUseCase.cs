using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Application.Ports.Outbound.Investments;

namespace FresiaFlow.Application.UseCases.Investments;

/// <summary>
/// Caso de uso para buscar activos financieros y obtener datos de mercado.
/// </summary>
public class SearchAssetsUseCase : ISearchAssetsUseCase
{
    private readonly IMarketDataProvider _marketDataProvider;

    public SearchAssetsUseCase(IMarketDataProvider marketDataProvider)
    {
        _marketDataProvider = marketDataProvider;
    }

    public async Task<IReadOnlyCollection<AssetSearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        return (await _marketDataProvider.SearchAssetsAsync(query, cancellationToken)).AsReadOnly();
    }

    public async Task<MarketQuote?> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default)
    {
        return await _marketDataProvider.GetQuoteAsync(symbol, cancellationToken);
    }

    public async Task<IReadOnlyCollection<MarketNews>> GetNewsAsync(string? symbol = null, int limit = 20, CancellationToken cancellationToken = default)
    {
        return (await _marketDataProvider.GetNewsAsync(symbol, limit, cancellationToken)).AsReadOnly();
    }
}
