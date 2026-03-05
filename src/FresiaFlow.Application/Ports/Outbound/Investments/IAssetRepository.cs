using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para persistencia de activos financieros.
/// </summary>
public interface IAssetRepository
{
    Task<Asset?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Asset?> GetBySymbolAsync(string symbol, CancellationToken cancellationToken = default);
    Task<List<Asset>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<List<Asset>> SearchAsync(string query, AssetType? type = null, CancellationToken cancellationToken = default);
    Task<Asset> AddAsync(Asset asset, CancellationToken cancellationToken = default);
    Task UpdateAsync(Asset asset, CancellationToken cancellationToken = default);
}
