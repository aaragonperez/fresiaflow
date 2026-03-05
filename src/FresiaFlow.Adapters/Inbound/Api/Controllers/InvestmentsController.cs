using FresiaFlow.Application.Ports.Inbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.AspNetCore.Mvc;

namespace FresiaFlow.Adapters.Inbound.Api.Controllers;

/// <summary>
/// Controlador REST para el módulo de Asesor de Inversiones con IA.
/// Proporciona endpoints para gestionar portfolios, obtener recomendaciones,
/// consultar datos de mercado y gestionar watchlists.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class InvestmentsController : ControllerBase
{
    private readonly IInvestmentDashboardUseCase _dashboardUseCase;
    private readonly IManagePortfolioUseCase _portfolioUseCase;
    private readonly IGenerateRecommendationsUseCase _recommendationsUseCase;
    private readonly IManageWatchlistUseCase _watchlistUseCase;
    private readonly ISearchAssetsUseCase _searchAssetsUseCase;

    public InvestmentsController(
        IInvestmentDashboardUseCase dashboardUseCase,
        IManagePortfolioUseCase portfolioUseCase,
        IGenerateRecommendationsUseCase recommendationsUseCase,
        IManageWatchlistUseCase watchlistUseCase,
        ISearchAssetsUseCase searchAssetsUseCase)
    {
        _dashboardUseCase = dashboardUseCase;
        _portfolioUseCase = portfolioUseCase;
        _recommendationsUseCase = recommendationsUseCase;
        _watchlistUseCase = watchlistUseCase;
        _searchAssetsUseCase = searchAssetsUseCase;
    }

    // ===== DASHBOARD =====

    /// <summary>
    /// Obtiene el dashboard completo de inversiones.
    /// </summary>
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(CancellationToken cancellationToken)
    {
        var result = await _dashboardUseCase.GetDashboardAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el resumen del mercado (índices principales y noticias).
    /// </summary>
    [HttpGet("market-overview")]
    public async Task<IActionResult> GetMarketOverview(CancellationToken cancellationToken)
    {
        var result = await _dashboardUseCase.GetMarketOverviewAsync(cancellationToken);
        return Ok(result);
    }

    // ===== PORTFOLIO =====

    /// <summary>
    /// Crea un nuevo portfolio de inversiones.
    /// </summary>
    [HttpPost("portfolios")]
    public async Task<IActionResult> CreatePortfolio(
        [FromBody] CreatePortfolioRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreatePortfolioCommand(
            request.Name, request.RiskProfile, request.InitialCapital,
            request.Currency ?? "EUR", request.Description);

        var result = await _portfolioUseCase.CreatePortfolioAsync(command, cancellationToken);
        return CreatedAtAction(nameof(GetPortfolio), new { id = result.Id }, result);
    }

    /// <summary>
    /// Obtiene el detalle de un portfolio.
    /// </summary>
    [HttpGet("portfolios/{id}")]
    public async Task<IActionResult> GetPortfolio(Guid id, CancellationToken cancellationToken)
    {
        var result = await _portfolioUseCase.GetPortfolioAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Añade una posición al portfolio.
    /// </summary>
    [HttpPost("portfolios/{id}/positions")]
    public async Task<IActionResult> AddPosition(
        Guid id,
        [FromBody] AddPositionRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddPositionCommand(
            id, request.Symbol, request.Quantity,
            request.BuyPrice, request.BuyDate, request.Notes);

        await _portfolioUseCase.AddPositionAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Cierra una posición del portfolio.
    /// </summary>
    [HttpPost("portfolios/{portfolioId}/positions/{positionId}/close")]
    public async Task<IActionResult> ClosePosition(
        Guid portfolioId, Guid positionId,
        [FromBody] ClosePositionRequest request,
        CancellationToken cancellationToken)
    {
        await _portfolioUseCase.ClosePositionAsync(portfolioId, positionId, request.SellPrice, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Actualiza el perfil de riesgo del portfolio.
    /// </summary>
    [HttpPatch("portfolios/{id}/risk-profile")]
    public async Task<IActionResult> UpdateRiskProfile(
        Guid id,
        [FromBody] UpdateRiskProfileRequest request,
        CancellationToken cancellationToken)
    {
        await _portfolioUseCase.UpdateRiskProfileAsync(id, request.RiskLevel, cancellationToken);
        return Ok();
    }

    // ===== RECOMENDACIONES IA =====

    /// <summary>
    /// Genera recomendaciones de inversión para un activo usando IA.
    /// </summary>
    [HttpPost("recommendations/asset")]
    public async Task<IActionResult> GenerateRecommendation(
        [FromBody] GenerateRecommendationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _recommendationsUseCase.GenerateForAssetAsync(
            request.Symbol, request.RiskProfile, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Genera recomendaciones para todos los activos de una watchlist.
    /// </summary>
    [HttpPost("recommendations/watchlist/{watchlistId}")]
    public async Task<IActionResult> GenerateWatchlistRecommendations(
        Guid watchlistId,
        [FromBody] GenerateWatchlistRecommendationRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _recommendationsUseCase.GenerateForWatchlistAsync(
            watchlistId, request.RiskProfile, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Analiza el portfolio completo y sugiere rebalanceos.
    /// </summary>
    [HttpPost("portfolios/{id}/analyze")]
    public async Task<IActionResult> AnalyzePortfolio(Guid id, CancellationToken cancellationToken)
    {
        var result = await _recommendationsUseCase.AnalyzePortfolioAsync(id, cancellationToken);
        return Ok(result);
    }

    // ===== WATCHLISTS =====

    /// <summary>
    /// Obtiene todas las watchlists.
    /// </summary>
    [HttpGet("watchlists")]
    public async Task<IActionResult> GetWatchlists(CancellationToken cancellationToken)
    {
        var result = await _watchlistUseCase.GetAllWatchlistsAsync(cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Crea una nueva watchlist.
    /// </summary>
    [HttpPost("watchlists")]
    public async Task<IActionResult> CreateWatchlist(
        [FromBody] CreateWatchlistRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _watchlistUseCase.CreateWatchlistAsync(request.Name, cancellationToken);
        return CreatedAtAction(nameof(GetWatchlists), result);
    }

    /// <summary>
    /// Añade un activo a una watchlist.
    /// </summary>
    [HttpPost("watchlists/{id}/assets")]
    public async Task<IActionResult> AddToWatchlist(
        Guid id,
        [FromBody] AddToWatchlistRequest request,
        CancellationToken cancellationToken)
    {
        await _watchlistUseCase.AddAssetToWatchlistAsync(id, request.Symbol, request.Notes, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Elimina un activo de una watchlist.
    /// </summary>
    [HttpDelete("watchlists/{watchlistId}/assets/{assetId}")]
    public async Task<IActionResult> RemoveFromWatchlist(
        Guid watchlistId, Guid assetId, CancellationToken cancellationToken)
    {
        await _watchlistUseCase.RemoveAssetFromWatchlistAsync(watchlistId, assetId, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Establece alertas de precio para un elemento de watchlist.
    /// </summary>
    [HttpPatch("watchlists/{watchlistId}/items/{itemId}/alerts")]
    public async Task<IActionResult> SetPriceAlerts(
        Guid watchlistId, Guid itemId,
        [FromBody] SetPriceAlertsRequest request,
        CancellationToken cancellationToken)
    {
        await _watchlistUseCase.SetPriceAlertsAsync(watchlistId, itemId, request.Above, request.Below, cancellationToken);
        return Ok();
    }

    /// <summary>
    /// Elimina una watchlist.
    /// </summary>
    [HttpDelete("watchlists/{id}")]
    public async Task<IActionResult> DeleteWatchlist(Guid id, CancellationToken cancellationToken)
    {
        await _watchlistUseCase.DeleteWatchlistAsync(id, cancellationToken);
        return NoContent();
    }

    // ===== BÚSQUEDA Y DATOS DE MERCADO =====

    /// <summary>
    /// Busca activos financieros por nombre o símbolo.
    /// </summary>
    [HttpGet("assets/search")]
    public async Task<IActionResult> SearchAssets([FromQuery] string query, CancellationToken cancellationToken)
    {
        var result = await _searchAssetsUseCase.SearchAsync(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene la cotización actual de un activo.
    /// </summary>
    [HttpGet("assets/{symbol}/quote")]
    public async Task<IActionResult> GetQuote(string symbol, CancellationToken cancellationToken)
    {
        var result = await _searchAssetsUseCase.GetQuoteAsync(symbol, cancellationToken);
        if (result == null) return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Obtiene noticias del mercado, opcionalmente filtradas por activo.
    /// </summary>
    [HttpGet("news")]
    public async Task<IActionResult> GetNews(
        [FromQuery] string? symbol,
        [FromQuery] int limit = 20,
        CancellationToken cancellationToken = default)
    {
        var result = await _searchAssetsUseCase.GetNewsAsync(symbol, limit, cancellationToken);
        return Ok(result);
    }
}

// ===== REQUEST DTOs =====

public record CreatePortfolioRequest(
    string Name,
    RiskLevel RiskProfile,
    decimal InitialCapital,
    string? Currency = "EUR",
    string? Description = null);

public record AddPositionRequest(
    string Symbol,
    decimal Quantity,
    decimal BuyPrice,
    DateTime BuyDate,
    string? Notes = null);

public record ClosePositionRequest(decimal SellPrice);

public record UpdateRiskProfileRequest(RiskLevel RiskLevel);

public record GenerateRecommendationRequest(
    string Symbol,
    RiskLevel RiskProfile = RiskLevel.Medium);

public record GenerateWatchlistRecommendationRequest(
    RiskLevel RiskProfile = RiskLevel.Medium);

public record CreateWatchlistRequest(string Name);

public record AddToWatchlistRequest(string Symbol, string? Notes = null);

public record SetPriceAlertsRequest(decimal? Above, decimal? Below);
