namespace FresiaFlow.Application.Ports.Inbound.Investments;

/// <summary>
/// Puerto de entrada para gestionar listas de seguimiento.
/// </summary>
public interface IManageWatchlistUseCase
{
    Task<WatchlistSummaryDto> CreateWatchlistAsync(string name, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<WatchlistSummaryDto>> GetAllWatchlistsAsync(CancellationToken cancellationToken = default);
    Task AddAssetToWatchlistAsync(Guid watchlistId, string symbol, string? notes = null, CancellationToken cancellationToken = default);
    Task RemoveAssetFromWatchlistAsync(Guid watchlistId, Guid assetId, CancellationToken cancellationToken = default);
    Task SetPriceAlertsAsync(Guid watchlistId, Guid itemId, decimal? above, decimal? below, CancellationToken cancellationToken = default);
    Task DeleteWatchlistAsync(Guid watchlistId, CancellationToken cancellationToken = default);
}
