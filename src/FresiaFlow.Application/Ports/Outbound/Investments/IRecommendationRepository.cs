using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para persistencia de recomendaciones de inversión.
/// </summary>
public interface IRecommendationRepository
{
    Task<List<InvestmentRecommendation>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<List<InvestmentRecommendation>> GetByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default);
    Task<InvestmentRecommendation> AddAsync(InvestmentRecommendation recommendation, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<InvestmentRecommendation> recommendations, CancellationToken cancellationToken = default);
    Task ExpireOlderThanAsync(DateTime cutoff, CancellationToken cancellationToken = default);
}
