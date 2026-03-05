using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para persistencia de watchlists.
/// </summary>
public interface IWatchlistRepository
{
    Task<Watchlist?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Watchlist>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Watchlist> AddAsync(Watchlist watchlist, CancellationToken cancellationToken = default);
    Task UpdateAsync(Watchlist watchlist, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
