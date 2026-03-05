using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FresiaFlow.Adapters.Outbound.Persistence;

/// <summary>
/// Implementación del repositorio de datos de mercado usando EF Core.
/// </summary>
public class EfMarketDataRepository : IMarketDataRepository
{
    private readonly FresiaFlowDbContext _context;

    public EfMarketDataRepository(FresiaFlowDbContext context)
    {
        _context = context;
    }

    public async Task<List<MarketData>> GetByAssetIdAsync(Guid assetId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default)
    {
        var query = _context.MarketDataEntries.Where(m => m.AssetId == assetId);

        if (from.HasValue)
            query = query.Where(m => m.Date >= from.Value);
        if (to.HasValue)
            query = query.Where(m => m.Date <= to.Value);

        return await query.OrderBy(m => m.Date).ToListAsync(cancellationToken);
    }

    public async Task<MarketData?> GetLatestByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        return await _context.MarketDataEntries
            .Where(m => m.AssetId == assetId)
            .OrderByDescending(m => m.Date)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<MarketData> dataPoints, CancellationToken cancellationToken = default)
    {
        await _context.MarketDataEntries.AddRangeAsync(dataPoints, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsForDateAsync(Guid assetId, DateTime date, CancellationToken cancellationToken = default)
    {
        return await _context.MarketDataEntries.AnyAsync(
            m => m.AssetId == assetId && m.Date.Date == date.Date, cancellationToken);
    }
}
