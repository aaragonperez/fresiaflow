using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para persistencia de datos de mercado.
/// </summary>
public interface IMarketDataRepository
{
    Task<List<MarketData>> GetByAssetIdAsync(Guid assetId, DateTime? from = null, DateTime? to = null, CancellationToken cancellationToken = default);
    Task<MarketData?> GetLatestByAssetIdAsync(Guid assetId, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<MarketData> dataPoints, CancellationToken cancellationToken = default);
    Task<bool> ExistsForDateAsync(Guid assetId, DateTime date, CancellationToken cancellationToken = default);
}
