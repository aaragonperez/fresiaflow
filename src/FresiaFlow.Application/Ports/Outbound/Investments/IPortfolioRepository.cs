using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para persistencia de portfolios de inversión.
/// </summary>
public interface IPortfolioRepository
{
    Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Portfolio>> GetAllActiveAsync(CancellationToken cancellationToken = default);
    Task<Portfolio> AddAsync(Portfolio portfolio, CancellationToken cancellationToken = default);
    Task UpdateAsync(Portfolio portfolio, CancellationToken cancellationToken = default);
}
