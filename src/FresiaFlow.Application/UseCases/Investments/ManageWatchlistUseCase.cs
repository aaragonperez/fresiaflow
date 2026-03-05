using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.UseCases.Investments;

/// <summary>
/// Caso de uso para gestionar listas de seguimiento.
/// </summary>
public class ManageWatchlistUseCase : IManageWatchlistUseCase
{
    private readonly IWatchlistRepository _watchlistRepository;
    private readonly IAssetRepository _assetRepository;
    private readonly IMarketDataProvider _marketDataProvider;

    public ManageWatchlistUseCase(
        IWatchlistRepository watchlistRepository,
        IAssetRepository assetRepository,
        IMarketDataProvider marketDataProvider)
    {
        _watchlistRepository = watchlistRepository;
        _assetRepository = assetRepository;
        _marketDataProvider = marketDataProvider;
    }

    public async Task<WatchlistSummaryDto> CreateWatchlistAsync(string name, CancellationToken cancellationToken = default)
    {
        var watchlist = new Watchlist(name);
        await _watchlistRepository.AddAsync(watchlist, cancellationToken);
        return new WatchlistSummaryDto(watchlist.Id, watchlist.Name, 0, Array.Empty<WatchlistItemDto>());
    }

    public async Task<IReadOnlyCollection<WatchlistSummaryDto>> GetAllWatchlistsAsync(CancellationToken cancellationToken = default)
    {
        var watchlists = await _watchlistRepository.GetAllAsync(cancellationToken);
        var results = new List<WatchlistSummaryDto>();

        foreach (var wl in watchlists)
        {
            var items = new List<WatchlistItemDto>();
            foreach (var item in wl.Items)
            {
                var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken);
                if (asset == null) continue;

                var quote = await _marketDataProvider.GetQuoteAsync(asset.Symbol, cancellationToken);
                items.Add(new WatchlistItemDto(
                    item.Id, asset.Symbol, asset.Name,
                    quote?.Price ?? 0, quote?.ChangePercent ?? 0,
                    item.AlertPriceAbove, item.AlertPriceBelow));
            }
            results.Add(new WatchlistSummaryDto(wl.Id, wl.Name, wl.Items.Count, items));
        }

        return results;
    }

    public async Task AddAssetToWatchlistAsync(Guid watchlistId, string symbol, string? notes = null, CancellationToken cancellationToken = default)
    {
        var watchlist = await _watchlistRepository.GetByIdAsync(watchlistId, cancellationToken)
            ?? throw new InvalidOperationException("Watchlist no encontrada.");

        var asset = await _assetRepository.GetBySymbolAsync(symbol, cancellationToken);
        if (asset == null)
        {
            var searchResults = await _marketDataProvider.SearchAssetsAsync(symbol, cancellationToken);
            var match = searchResults.FirstOrDefault(r => r.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase))
                ?? throw new InvalidOperationException($"Activo '{symbol}' no encontrado.");

            asset = new Asset(
                match.Symbol, match.Name,
                Enum.TryParse<AssetType>(match.Type, true, out var assetType) ? assetType : AssetType.Stock,
                match.Exchange, match.Currency);
            await _assetRepository.AddAsync(asset, cancellationToken);
        }

        watchlist.AddAsset(asset.Id, notes);
        await _watchlistRepository.UpdateAsync(watchlist, cancellationToken);
    }

    public async Task RemoveAssetFromWatchlistAsync(Guid watchlistId, Guid assetId, CancellationToken cancellationToken = default)
    {
        var watchlist = await _watchlistRepository.GetByIdAsync(watchlistId, cancellationToken)
            ?? throw new InvalidOperationException("Watchlist no encontrada.");

        watchlist.RemoveAsset(assetId);
        await _watchlistRepository.UpdateAsync(watchlist, cancellationToken);
    }

    public async Task SetPriceAlertsAsync(Guid watchlistId, Guid itemId, decimal? above, decimal? below, CancellationToken cancellationToken = default)
    {
        var watchlist = await _watchlistRepository.GetByIdAsync(watchlistId, cancellationToken)
            ?? throw new InvalidOperationException("Watchlist no encontrada.");

        var item = watchlist.Items.FirstOrDefault(i => i.Id == itemId)
            ?? throw new InvalidOperationException("Elemento no encontrado en la watchlist.");

        item.SetPriceAlerts(above, below);
        await _watchlistRepository.UpdateAsync(watchlist, cancellationToken);
    }

    public async Task DeleteWatchlistAsync(Guid watchlistId, CancellationToken cancellationToken = default)
    {
        await _watchlistRepository.DeleteAsync(watchlistId, cancellationToken);
    }
}
