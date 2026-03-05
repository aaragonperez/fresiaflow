using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.EntityFrameworkCore;

namespace FresiaFlow.Adapters.Outbound.Persistence;

/// <summary>
/// Implementación del repositorio de portfolios usando EF Core.
/// </summary>
public class EfPortfolioRepository : IPortfolioRepository
{
    private readonly FresiaFlowDbContext _context;

    public EfPortfolioRepository(FresiaFlowDbContext context)
    {
        _context = context;
    }

    public async Task<Portfolio?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Portfolios
            .Include(p => p.Positions)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<List<Portfolio>> GetAllActiveAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Portfolios
            .Include(p => p.Positions)
            .Where(p => p.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<Portfolio> AddAsync(Portfolio portfolio, CancellationToken cancellationToken = default)
    {
        await _context.Portfolios.AddAsync(portfolio, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return portfolio;
    }

    public async Task UpdateAsync(Portfolio portfolio, CancellationToken cancellationToken = default)
    {
        _context.Portfolios.Update(portfolio);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
