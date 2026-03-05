using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FresiaFlow.Adapters.Outbound.Persistence;

/// <summary>
/// Implementación del repositorio de activos financieros usando EF Core.
/// </summary>
public class EfAssetRepository : IAssetRepository
{
    private readonly FresiaFlowDbContext _context;

    public EfAssetRepository(FresiaFlowDbContext context)
    {
        _context = context;
    }

    public async Task<Asset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Assets.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);
    }

    public async Task<Asset?> GetBySymbolAsync(string symbol, CancellationToken cancellationToken = default)
    {
        return await _context.Assets.FirstOrDefaultAsync(
            a => a.Symbol == symbol && a.IsActive, cancellationToken);
    }

    public async Task<List<Asset>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Assets.Where(a => a.IsActive).ToListAsync(cancellationToken);
    }

    public async Task<List<Asset>> SearchAsync(string query, AssetType? type = null, CancellationToken cancellationToken = default)
    {
        var q = _context.Assets.Where(a => a.IsActive &&
            (a.Symbol.Contains(query) || a.Name.Contains(query)));

        if (type.HasValue)
            q = q.Where(a => a.Type == type.Value);

        return await q.Take(20).ToListAsync(cancellationToken);
    }

    public async Task<Asset> AddAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        await _context.Assets.AddAsync(asset, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return asset;
    }

    public async Task UpdateAsync(Asset asset, CancellationToken cancellationToken = default)
    {
        _context.Assets.Update(asset);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
