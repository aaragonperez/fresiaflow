using FresiaFlow.Application.Ports.Outbound.Investments;

namespace FresiaFlow.Application.Ports.Inbound.Investments;

/// <summary>
/// Puerto de entrada para buscar activos financieros.
/// </summary>
public interface ISearchAssetsUseCase
{
    Task<IReadOnlyCollection<AssetSearchResult>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<MarketQuote?> GetQuoteAsync(string symbol, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<MarketNews>> GetNewsAsync(string? symbol = null, int limit = 20, CancellationToken cancellationToken = default);
}
