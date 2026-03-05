using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FresiaFlow.Adapters.Outbound.Persistence;

/// <summary>
/// Implementación del repositorio de watchlists usando EF Core.
/// </summary>
public class EfWatchlistRepository : IWatchlistRepository
{
    private readonly FresiaFlowDbContext _context;

    public EfWatchlistRepository(FresiaFlowDbContext context)
    {
        _context = context;
    }

    public async Task<Watchlist?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Watchlists
            .Include(w => w.Items)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<List<Watchlist>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Watchlists
            .Include(w => w.Items)
            .ToListAsync(cancellationToken);
    }

    public async Task<Watchlist> AddAsync(Watchlist watchlist, CancellationToken cancellationToken = default)
    {
        await _context.Watchlists.AddAsync(watchlist, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return watchlist;
    }

    public async Task UpdateAsync(Watchlist watchlist, CancellationToken cancellationToken = default)
    {
        _context.Watchlists.Update(watchlist);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var watchlist = await _context.Watchlists.FindAsync(new object[] { id }, cancellationToken);
        if (watchlist != null)
        {
            _context.Watchlists.Remove(watchlist);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
