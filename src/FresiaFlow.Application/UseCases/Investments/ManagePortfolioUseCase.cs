using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.UseCases.Investments;

/// <summary>
/// Caso de uso para gestionar portfolios de inversión.
/// </summary>
public class ManagePortfolioUseCase : IManagePortfolioUseCase
{
    private readonly IPortfolioRepository _portfolioRepository;
    private readonly IAssetRepository _assetRepository;
    private readonly IMarketDataProvider _marketDataProvider;

    public ManagePortfolioUseCase(
        IPortfolioRepository portfolioRepository,
        IAssetRepository assetRepository,
        IMarketDataProvider marketDataProvider)
    {
        _portfolioRepository = portfolioRepository;
        _assetRepository = assetRepository;
        _marketDataProvider = marketDataProvider;
    }

    public async Task<PortfolioSummaryDto> CreatePortfolioAsync(CreatePortfolioCommand command, CancellationToken cancellationToken = default)
    {
        var portfolio = new Portfolio(
            command.Name,
            command.RiskProfile,
            command.InitialCapital,
            command.Currency,
            command.Description);

        await _portfolioRepository.AddAsync(portfolio, cancellationToken);

        return new PortfolioSummaryDto(
            portfolio.Id, portfolio.Name, 0, 0, 0, 0,
            portfolio.RiskProfile, Array.Empty<PositionSummaryDto>());
    }

    public async Task<PortfolioSummaryDto> GetPortfolioAsync(Guid portfolioId, CancellationToken cancellationToken = default)
    {
        var portfolio = await _portfolioRepository.GetByIdAsync(portfolioId, cancellationToken)
            ?? throw new InvalidOperationException("Portfolio no encontrado.");

        var positions = new List<PositionSummaryDto>();
        decimal totalCurrentValue = 0;

        foreach (var pos in portfolio.Positions.Where(p => p.IsOpen))
        {
            var asset = await _assetRepository.GetByIdAsync(pos.AssetId, cancellationToken);
            if (asset == null) continue;

            var quote = await _marketDataProvider.GetQuoteAsync(asset.Symbol, cancellationToken);
            var currentPrice = quote?.Price ?? pos.BuyPrice;
            var posValue = pos.Quantity * currentPrice;
            totalCurrentValue += posValue;

            positions.Add(new PositionSummaryDto(
                pos.Id, asset.Symbol, asset.Name, asset.Type,
                pos.Quantity, pos.BuyPrice, currentPrice,
                pos.BuyPrice != 0 ? (currentPrice - pos.BuyPrice) / pos.BuyPrice * 100 : 0,
                0));
        }

        var positionsWithAllocation = positions.Select(p =>
            p with { AllocationPercent = totalCurrentValue != 0 ? (p.Quantity * p.CurrentPrice) / totalCurrentValue * 100 : 0 })
            .ToList();

        var totalInvested = portfolio.TotalInvested;
        var totalReturn = totalCurrentValue - totalInvested;
        var totalReturnPercent = totalInvested != 0 ? totalReturn / totalInvested * 100 : 0;

        return new PortfolioSummaryDto(
            portfolio.Id, portfolio.Name, totalInvested, totalCurrentValue,
            totalReturn, totalReturnPercent, portfolio.RiskProfile, positionsWithAllocation);
    }

    public async Task AddPositionAsync(AddPositionCommand command, CancellationToken cancellationToken = default)
    {
        var portfolio = await _portfolioRepository.GetByIdAsync(command.PortfolioId, cancellationToken)
            ?? throw new InvalidOperationException("Portfolio no encontrado.");

        var asset = await _assetRepository.GetBySymbolAsync(command.Symbol, cancellationToken);
        if (asset == null)
        {
            var searchResults = await _marketDataProvider.SearchAssetsAsync(command.Symbol, cancellationToken);
            var match = searchResults.FirstOrDefault(r => r.Symbol.Equals(command.Symbol, StringComparison.OrdinalIgnoreCase));
            if (match == null)
                throw new InvalidOperationException($"Activo '{command.Symbol}' no encontrado.");

            asset = new Asset(
                match.Symbol, match.Name,
                Enum.TryParse<AssetType>(match.Type, true, out var assetType) ? assetType : AssetType.Stock,
                match.Exchange, match.Currency);
            await _assetRepository.AddAsync(asset, cancellationToken);
        }

        var position = new PortfolioPosition(
            portfolio.Id, asset.Id, command.Quantity,
            command.BuyPrice, command.BuyDate, command.Notes);

        portfolio.AddPosition(position);
        await _portfolioRepository.UpdateAsync(portfolio, cancellationToken);
    }

    public async Task ClosePositionAsync(Guid portfolioId, Guid positionId, decimal sellPrice, CancellationToken cancellationToken = default)
    {
        var portfolio = await _portfolioRepository.GetByIdAsync(portfolioId, cancellationToken)
            ?? throw new InvalidOperationException("Portfolio no encontrado.");

        portfolio.ClosePosition(positionId, sellPrice);
        await _portfolioRepository.UpdateAsync(portfolio, cancellationToken);
    }

    public async Task UpdateRiskProfileAsync(Guid portfolioId, RiskLevel riskLevel, CancellationToken cancellationToken = default)
    {
        var portfolio = await _portfolioRepository.GetByIdAsync(portfolioId, cancellationToken)
            ?? throw new InvalidOperationException("Portfolio no encontrado.");

        portfolio.UpdateRiskProfile(riskLevel);
        await _portfolioRepository.UpdateAsync(portfolio, cancellationToken);
    }
}
