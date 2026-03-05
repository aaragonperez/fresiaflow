using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Inbound.Investments;

/// <summary>
/// Puerto de entrada para generar recomendaciones de inversión con IA.
/// </summary>
public interface IGenerateRecommendationsUseCase
{
    Task<IReadOnlyCollection<RecommendationDto>> GenerateForAssetAsync(string symbol, RiskLevel riskProfile, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<RecommendationDto>> GenerateForWatchlistAsync(Guid watchlistId, RiskLevel riskProfile, CancellationToken cancellationToken = default);
    Task<PortfolioAnalysisDto> AnalyzePortfolioAsync(Guid portfolioId, CancellationToken cancellationToken = default);
}

public record PortfolioAnalysisDto(
    decimal TotalValue,
    decimal TotalReturn,
    decimal TotalReturnPercent,
    string RiskAssessment,
    string DiversificationScore,
    IReadOnlyCollection<RebalanceActionDto> SuggestedActions,
    string Summary);

public record RebalanceActionDto(
    string Symbol,
    string Action,
    decimal? SuggestedAllocation,
    string Reason);
