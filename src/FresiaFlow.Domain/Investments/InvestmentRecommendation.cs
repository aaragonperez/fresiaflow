namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Recomendación de inversión generada por el modelo de IA.
/// Incluye análisis predictivo, fundamentales y sentimiento de mercado.
/// </summary>
public class InvestmentRecommendation
{
    public Guid Id { get; private set; }
    public Guid AssetId { get; private set; }
    public RecommendationAction Action { get; private set; }
    public RiskLevel Risk { get; private set; }
    public decimal ConfidenceScore { get; private set; }
    public decimal CurrentPrice { get; private set; }
    public decimal? TargetPrice { get; private set; }
    public decimal? StopLoss { get; private set; }
    public string Rationale { get; private set; } = string.Empty;
    public string? TechnicalAnalysis { get; private set; }
    public string? FundamentalAnalysis { get; private set; }
    public MarketSentiment Sentiment { get; private set; }
    public string? SentimentSources { get; private set; }
    public string TimeHorizon { get; private set; } = string.Empty;
    public decimal? ExpectedReturn { get; private set; }
    public DateTime GeneratedAt { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public bool IsActive { get; private set; }

    private InvestmentRecommendation() { } // EF Core

    public InvestmentRecommendation(
        Guid assetId,
        RecommendationAction action,
        RiskLevel risk,
        decimal confidenceScore,
        decimal currentPrice,
        string rationale,
        MarketSentiment sentiment,
        string timeHorizon,
        decimal? targetPrice = null,
        decimal? stopLoss = null,
        string? technicalAnalysis = null,
        string? fundamentalAnalysis = null,
        string? sentimentSources = null,
        decimal? expectedReturn = null,
        DateTime? expiresAt = null)
    {
        Id = Guid.NewGuid();
        AssetId = assetId;
        Action = action;
        Risk = risk;
        ConfidenceScore = Math.Clamp(confidenceScore, 0, 1);
        CurrentPrice = currentPrice;
        TargetPrice = targetPrice;
        StopLoss = stopLoss;
        Rationale = rationale;
        TechnicalAnalysis = technicalAnalysis;
        FundamentalAnalysis = fundamentalAnalysis;
        Sentiment = sentiment;
        SentimentSources = sentimentSources;
        TimeHorizon = timeHorizon;
        ExpectedReturn = expectedReturn;
        GeneratedAt = DateTime.UtcNow;
        ExpiresAt = expiresAt;
        IsActive = true;
    }

    public void Expire()
    {
        IsActive = false;
    }

    public decimal? PotentialGainPercent => TargetPrice.HasValue && CurrentPrice != 0
        ? (TargetPrice.Value - CurrentPrice) / CurrentPrice * 100
        : null;

    public decimal? PotentialLossPercent => StopLoss.HasValue && CurrentPrice != 0
        ? (StopLoss.Value - CurrentPrice) / CurrentPrice * 100
        : null;
}
