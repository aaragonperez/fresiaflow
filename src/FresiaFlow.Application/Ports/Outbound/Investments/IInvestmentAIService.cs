using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.Ports.Outbound.Investments;

/// <summary>
/// Puerto de salida para el servicio de IA que genera análisis y predicciones de inversión.
/// Utiliza modelos de lenguaje para analizar datos fundamentales, técnicos y sentimiento.
/// </summary>
public interface IInvestmentAIService
{
    /// <summary>
    /// Genera recomendaciones de inversión basadas en datos de mercado, fundamentales y noticias.
    /// </summary>
    Task<AIInvestmentAnalysis> AnalyzeAssetAsync(
        string symbol,
        List<MarketDataPoint> historicalData,
        MarketQuote currentQuote,
        List<MarketNews> recentNews,
        RiskLevel userRiskProfile,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Genera un análisis del portfolio completo con sugerencias de rebalanceo.
    /// </summary>
    Task<PortfolioAnalysis> AnalyzePortfolioAsync(
        List<PortfolioPositionData> positions,
        RiskLevel riskProfile,
        decimal totalCapital,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Genera un resumen de mercado diario con las principales oportunidades.
    /// </summary>
    Task<MarketDailySummary> GenerateDailySummaryAsync(
        List<MarketQuote> topMovers,
        List<MarketNews> topNews,
        RiskLevel userRiskProfile,
        CancellationToken cancellationToken = default);
}

public record AIInvestmentAnalysis(
    RecommendationAction Action,
    decimal ConfidenceScore,
    decimal? TargetPrice,
    decimal? StopLoss,
    RiskLevel Risk,
    string Rationale,
    string TechnicalAnalysis,
    string FundamentalAnalysis,
    MarketSentiment Sentiment,
    string TimeHorizon,
    decimal? ExpectedReturn);

public record PortfolioPositionData(
    string Symbol,
    string Name,
    decimal Quantity,
    decimal BuyPrice,
    decimal CurrentPrice,
    decimal AllocationPercent);

public record PortfolioAnalysis(
    decimal TotalValue,
    decimal TotalReturn,
    decimal TotalReturnPercent,
    string RiskAssessment,
    string DiversificationScore,
    List<RebalanceAction> SuggestedActions,
    string Summary);

public record RebalanceAction(
    string Symbol,
    string Action,
    decimal? SuggestedAllocation,
    string Reason);

public record MarketDailySummary(
    string MarketOverview,
    MarketSentiment OverallSentiment,
    List<string> TopOpportunities,
    List<string> TopRisks,
    List<string> KeyEvents,
    string Recommendation);
