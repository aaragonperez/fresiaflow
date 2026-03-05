using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Inbound.Investments;

/// <summary>
/// Puerto de entrada para gestionar portfolios de inversión.
/// </summary>
public interface IManagePortfolioUseCase
{
    Task<PortfolioSummaryDto> CreatePortfolioAsync(CreatePortfolioCommand command, CancellationToken cancellationToken = default);
    Task<PortfolioSummaryDto> GetPortfolioAsync(Guid portfolioId, CancellationToken cancellationToken = default);
    Task AddPositionAsync(AddPositionCommand command, CancellationToken cancellationToken = default);
    Task ClosePositionAsync(Guid portfolioId, Guid positionId, decimal sellPrice, CancellationToken cancellationToken = default);
    Task UpdateRiskProfileAsync(Guid portfolioId, RiskLevel riskLevel, CancellationToken cancellationToken = default);
}

public record CreatePortfolioCommand(
    string Name,
    RiskLevel RiskProfile,
    decimal InitialCapital,
    string Currency = "EUR",
    string? Description = null);

public record AddPositionCommand(
    Guid PortfolioId,
    string Symbol,
    decimal Quantity,
    decimal BuyPrice,
    DateTime BuyDate,
    string? Notes = null);
