using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Inbound.Investments;

/// <summary>
/// Puerto de entrada para el dashboard de inversiones.
/// </summary>
public interface IInvestmentDashboardUseCase
{
    Task<InvestmentDashboardResult> GetDashboardAsync(CancellationToken cancellationToken = default);
    Task<MarketOverviewResult> GetMarketOverviewAsync(CancellationToken cancellationToken = default);
}

public record InvestmentDashboardResult(
    PortfolioSummaryDto? Portfolio,
    IReadOnlyCollection<RecommendationDto> ActiveRecommendations,
    IReadOnlyCollection<WatchlistSummaryDto> Watchlists,
    MarketDailySummaryDto? DailySummary);

public record PortfolioSummaryDto(
    Guid Id,
    string Name,
    decimal TotalInvested,
    decimal CurrentValue,
    decimal TotalReturn,
    decimal TotalReturnPercent,
    RiskLevel RiskProfile,
    IReadOnlyCollection<PositionSummaryDto> Positions);

public record PositionSummaryDto(
    Guid PositionId,
    string Symbol,
    string Name,
    AssetType AssetType,
    decimal Quantity,
    decimal BuyPrice,
    decimal CurrentPrice,
    decimal ReturnPercent,
    decimal AllocationPercent);

public record RecommendationDto(
    Guid Id,
    string Symbol,
    string AssetName,
    AssetType AssetType,
    RecommendationAction Action,
    RiskLevel Risk,
    decimal ConfidenceScore,
    decimal CurrentPrice,
    decimal? TargetPrice,
    decimal? StopLoss,
    string Rationale,
    string? TechnicalAnalysis,
    string? FundamentalAnalysis,
    MarketSentiment Sentiment,
    string TimeHorizon,
    decimal? ExpectedReturn,
    DateTime GeneratedAt);

public record WatchlistSummaryDto(
    Guid Id,
    string Name,
    int ItemCount,
    IReadOnlyCollection<WatchlistItemDto> Items);

public record WatchlistItemDto(
    Guid Id,
    string Symbol,
    string Name,
    decimal CurrentPrice,
    decimal ChangePercent,
    decimal? AlertPriceAbove,
    decimal? AlertPriceBelow);

public record MarketDailySummaryDto(
    string MarketOverview,
    string OverallSentiment,
    IReadOnlyCollection<string> TopOpportunities,
    IReadOnlyCollection<string> TopRisks,
    IReadOnlyCollection<string> KeyEvents,
    string Recommendation,
    DateTime GeneratedAt);
