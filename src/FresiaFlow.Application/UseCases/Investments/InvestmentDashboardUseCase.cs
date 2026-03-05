using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;

namespace FresiaFlow.Application.UseCases.Investments;

/// <summary>
/// Caso de uso para el dashboard de inversiones.
/// Agrega información del portfolio, recomendaciones activas y resumen de mercado.
/// </summary>
public class InvestmentDashboardUseCase : IInvestmentDashboardUseCase
{
    private readonly IPortfolioRepository _portfolioRepository;
    private readonly IRecommendationRepository _recommendationRepository;
    private readonly IWatchlistRepository _watchlistRepository;
    private readonly IAssetRepository _assetRepository;
    private readonly IMarketDataProvider _marketDataProvider;
    private readonly IInvestmentAIService _aiService;

    public InvestmentDashboardUseCase(
        IPortfolioRepository portfolioRepository,
        IRecommendationRepository recommendationRepository,
        IWatchlistRepository watchlistRepository,
        IAssetRepository assetRepository,
        IMarketDataProvider marketDataProvider,
        IInvestmentAIService aiService)
    {
        _portfolioRepository = portfolioRepository;
        _recommendationRepository = recommendationRepository;
        _watchlistRepository = watchlistRepository;
        _assetRepository = assetRepository;
        _marketDataProvider = marketDataProvider;
        _aiService = aiService;
    }

    public async Task<InvestmentDashboardResult> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var portfolios = await _portfolioRepository.GetAllActiveAsync(cancellationToken);
        var mainPortfolio = portfolios.FirstOrDefault();

        PortfolioSummaryDto? portfolioSummary = null;
        if (mainPortfolio != null)
        {
            portfolioSummary = await BuildPortfolioSummary(mainPortfolio, cancellationToken);
        }

        var activeRecommendations = await _recommendationRepository.GetActiveAsync(cancellationToken);
        var recommendationDtos = new List<RecommendationDto>();
        foreach (var rec in activeRecommendations.Take(10))
        {
            var asset = await _assetRepository.GetByIdAsync(rec.AssetId, cancellationToken);
            if (asset == null) continue;

            recommendationDtos.Add(new RecommendationDto(
                rec.Id, asset.Symbol, asset.Name, asset.Type,
                rec.Action, rec.Risk, rec.ConfidenceScore,
                rec.CurrentPrice, rec.TargetPrice, rec.StopLoss,
                rec.Rationale, rec.TechnicalAnalysis, rec.FundamentalAnalysis,
                rec.Sentiment, rec.TimeHorizon, rec.ExpectedReturn, rec.GeneratedAt));
        }

        var watchlists = await _watchlistRepository.GetAllAsync(cancellationToken);
        var watchlistDtos = new List<WatchlistSummaryDto>();
        foreach (var wl in watchlists)
        {
            var items = new List<WatchlistItemDto>();
            foreach (var item in wl.Items)
            {
                var asset = await _assetRepository.GetByIdAsync(item.AssetId, cancellationToken);
                if (asset == null) continue;

                var quote = await _marketDataProvider.GetQuoteAsync(asset.Symbol, cancellationToken);
                items.Add(new WatchlistItemDto(
                    item.Id, asset.Symbol, asset.Name,
                    quote?.Price ?? 0, quote?.ChangePercent ?? 0,
                    item.AlertPriceAbove, item.AlertPriceBelow));
            }
            watchlistDtos.Add(new WatchlistSummaryDto(wl.Id, wl.Name, wl.Items.Count, items));
        }

        return new InvestmentDashboardResult(portfolioSummary, recommendationDtos, watchlistDtos, null);
    }

    public async Task<MarketOverviewResult> GetMarketOverviewAsync(CancellationToken cancellationToken = default)
    {
        var majorIndices = new[] { "^IBEX", "^STOXX50E", "^GSPC", "^DJI", "^IXIC" };
        var quotes = await _marketDataProvider.GetBatchQuotesAsync(majorIndices, cancellationToken);
        var news = await _marketDataProvider.GetNewsAsync(limit: 10, cancellationToken: cancellationToken);

        return new MarketOverviewResult(
            quotes.Select(q => new MarketIndexDto(q.Symbol, q.Name, q.Price, q.Change, q.ChangePercent)).ToList(),
            news.Select(n => new MarketNewsDto(n.Title, n.Summary, n.Source, n.Url, n.PublishedAt, n.Sentiment ?? "neutral")).ToList());
    }

    private async Task<PortfolioSummaryDto> BuildPortfolioSummary(Portfolio portfolio, CancellationToken cancellationToken)
    {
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

        // Calcular porcentaje de asignación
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
}

public record MarketOverviewResult(
    IReadOnlyCollection<MarketIndexDto> Indices,
    IReadOnlyCollection<MarketNewsDto> LatestNews);

public record MarketIndexDto(
    string Symbol,
    string Name,
    decimal Price,
    decimal Change,
    decimal ChangePercent);

public record MarketNewsDto(
    string Title,
    string Summary,
    string Source,
    string Url,
    DateTime PublishedAt,
    string Sentiment);
