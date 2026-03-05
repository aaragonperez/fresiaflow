using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FresiaFlow.Adapters.Outbound.Persistence;

/// <summary>
/// Implementación del repositorio de recomendaciones de inversión usando EF Core.
/// </summary>
public class EfRecommendationRepository : IRecommendationRepository
{
    private readonly FresiaFlowDbContext _context;

    public EfRecommendationRepository(FresiaFlowDbContext context)
    {
        _context = context;
    }

    public async Task<List<InvestmentRecommendation>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.InvestmentRecommendations
            .Where(r => r.IsActive)
            .OrderByDescending(r => r.ConfidenceScore)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<InvestmentRecommendation>> GetByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default)
    {
        return await _context.InvestmentRecommendations
            .Where(r => r.AssetId == assetId)
            .OrderByDescending(r => r.GeneratedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<InvestmentRecommendation> AddAsync(InvestmentRecommendation recommendation, CancellationToken cancellationToken = default)
    {
        await _context.InvestmentRecommendations.AddAsync(recommendation, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return recommendation;
    }

    public async Task AddRangeAsync(IEnumerable<InvestmentRecommendation> recommendations, CancellationToken cancellationToken = default)
    {
        await _context.InvestmentRecommendations.AddRangeAsync(recommendations, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExpireOlderThanAsync(DateTime cutoff, CancellationToken cancellationToken = default)
    {
        var expired = await _context.InvestmentRecommendations
            .Where(r => r.IsActive && (r.ExpiresAt.HasValue && r.ExpiresAt.Value < cutoff))
            .ToListAsync(cancellationToken);

        foreach (var rec in expired)
            rec.Expire();

        await _context.SaveChangesAsync(cancellationToken);
    }
}
