using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.Extensions.Logging;

namespace FresiaFlow.Application.UseCases.Investments;

/// <summary>
/// Caso de uso para generar recomendaciones de inversión usando IA.
/// Combina datos de mercado, análisis técnico y fundamental, y sentimiento
/// para producir recomendaciones accionables.
/// </summary>
public class GenerateRecommendationsUseCase : IGenerateRecommendationsUseCase
{
    private readonly IAssetRepository _assetRepository;
    private readonly IPortfolioRepository _portfolioRepository;
    private readonly IWatchlistRepository _watchlistRepository;
    private readonly IRecommendationRepository _recommendationRepository;
    private readonly IMarketDataProvider _marketDataProvider;
    private readonly IInvestmentAIService _aiService;
    private readonly ILogger<GenerateRecommendationsUseCase>? _logger;

    public GenerateRecommendationsUseCase(
        IAssetRepository assetRepository,
        IPortfolioRepository portfolioRepository,
        IWatchlistRepository watchlistRepository,
        IRecommendationRepository recommendationRepository,
        IMarketDataProvider marketDataProvider,
        IInvestmentAIService aiService,
        ILogger<GenerateRecommendationsUseCase>? logger = null)
    {
        _assetRepository = assetRepository;
        _portfolioRepository = portfolioRepository;
        _watchlistRepository = watchlistRepository;
        _recommendationRepository = recommendationRepository;
        _marketDataProvider = marketDataProvider;
        _aiService = aiService;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<RecommendationDto>> GenerateForAssetAsync(
        string symbol, RiskLevel riskProfile, CancellationToken cancellationToken = default)
    {
        _logger?.LogInformation("Generando recomendación para {Symbol}", symbol);

        var quote = await _marketDataProvider.GetQuoteAsync(symbol, cancellationToken);
        if (quote == null)
            throw new InvalidOperationException($"No se encontraron datos de mercado para '{symbol}'.");

        var historicalData = await _marketDataProvider.GetHistoricalDataAsync(
            symbol, DateTime.UtcNow.AddMonths(-6), DateTime.UtcNow, cancellationToken);

        var news = await _marketDataProvider.GetNewsAsync(symbol, 10, cancellationToken);

        var analysis = await _aiService.AnalyzeAssetAsync(
            symbol, historicalData, quote, news, riskProfile, cancellationToken);

        var asset = await _assetRepository.GetBySymbolAsync(symbol, cancellationToken);
        if (asset == null)
        {
            var searchResults = await _marketDataProvider.SearchAssetsAsync(symbol, cancellationToken);
            var match = searchResults.FirstOrDefault();
            asset = new Asset(
                symbol, match?.Name ?? symbol,
                Enum.TryParse<AssetType>(match?.Type, true, out var assetType) ? assetType : AssetType.Stock,
                match?.Exchange ?? "UNKNOWN", match?.Currency ?? "EUR");
            await _assetRepository.AddAsync(asset, cancellationToken);
        }

        var recommendation = new InvestmentRecommendation(
            asset.Id, analysis.Action, analysis.Risk, analysis.ConfidenceScore,
            quote.Price, analysis.Rationale, analysis.Sentiment, analysis.TimeHorizon,
            analysis.TargetPrice, analysis.StopLoss,
            analysis.TechnicalAnalysis, analysis.FundamentalAnalysis,
            null, analysis.ExpectedReturn,
            DateTime.UtcNow.AddDays(7));

        await _recommendationRepository.AddAsync(recommendation, cancellationToken);

        var dto = new RecommendationDto(
            recommendation.Id, asset.Symbol, asset.Name, asset.Type,
            recommendation.Action, recommendation.Risk, recommendation.ConfidenceScore,
            recommendation.CurrentPrice, recommendation.TargetPrice, recommendation.StopLoss,
            recommendation.Rationale, recommendation.TechnicalAnalysis, recommendation.FundamentalAnalysis,
            recommendation.Sentiment, recommendation.TimeHorizon, recommendation.ExpectedReturn,
            recommendation.GeneratedAt);

        return new[] { dto };
    }

    public async Task<IReadOnlyCollection<RecommendationDto>> GenerateForWatchlistAsync(
        Guid watchlistId, RiskLevel riskProfile, CancellationToken cancellationToken = default)
    {
        var watchlist = await _watchlistRepository.GetByIdAsync(watchlistId, cancellationToken)
            ?? throw new InvalidOperationException("Watchlist no encontrada.");

        var results = new List<RecommendationDto>();
        foreach (var item in watchlist.Items)
        {
            var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken);
            if (asset == null) continue;

            try
            {
                var recs = await GenerateForAssetAsync(asset.Symbol, riskProfile, cancellationToken);
                results.AddRange(recs);
            }
            catch (Exception ex)
            {
                _logger?.LogWarning(ex, "Error generando recomendación para {Symbol}", asset.Symbol);
            }
        }

        return results;
    }

    public async Task<PortfolioAnalysisDto> AnalyzePortfolioAsync(
        Guid portfolioId, CancellationToken cancellationToken = default)
    {
        var portfolio = await _portfolioRepository.GetByIdAsync(portfolioId, cancellationToken)
            ?? throw new InvalidOperationException("Portfolio no encontrado.");

        var positionData = new List<PortfolioPositionData>();
        decimal totalCurrentValue = 0;

        foreach (var pos in portfolio.Positions.Where(p => p.IsOpen))
        {
            var asset = await _assetRepository.GetByIdAsync(pos.AssetId, cancellationToken);
            if (asset == null) continue;

            var quote = await _marketDataProvider.GetQuoteAsync(asset.Symbol, cancellationToken);
            var currentPrice = quote?.Price ?? pos.BuyPrice;
            totalCurrentValue += pos.Quantity * currentPrice;

            positionData.Add(new PortfolioPositionData(
                asset.Symbol, asset.Name, pos.Quantity, pos.BuyPrice, currentPrice, 0));
        }

        var positionsWithAllocation = positionData.Select(p =>
            p with { AllocationPercent = totalCurrentValue != 0 ? (p.Quantity * p.CurrentPrice) / totalCurrentValue * 100 : 0 })
            .ToList();

        var analysis = await _aiService.AnalyzePortfolioAsync(
            positionsWithAllocation, portfolio.RiskProfile, portfolio.InitialCapital, cancellationToken);

        return new PortfolioAnalysisDto(
            analysis.TotalValue, analysis.TotalReturn, analysis.TotalReturnPercent,
            analysis.RiskAssessment, analysis.DiversificationScore,
            analysis.SuggestedActions.Select(a => new RebalanceActionDto(a.Symbol, a.Action, a.SuggestedAllocation, a.Reason)).ToList(),
            analysis.Summary);
    }
}
