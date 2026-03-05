using System.Text;
using System.Text.Json;
using FresiaFlow.Application.Ports.Outbound;
using FresiaFlow.Application.Ports.Outbound.Investments;
using FresiaFlow.Domain.Investments;
using Microsoft.Extensions.Logging;

namespace FresiaFlow.Adapters.Outbound.Investments;

/// <summary>
/// Adaptador que utiliza OpenAI para generar análisis y recomendaciones de inversión.
/// Construye prompts con datos de mercado, fundamentales y noticias para que
/// el modelo produzca análisis estructurados.
/// </summary>
public class InvestmentAIServiceAdapter : IInvestmentAIService
{
    private readonly IOpenAIClient _openAIClient;
    private readonly ILogger<InvestmentAIServiceAdapter>? _logger;

    public InvestmentAIServiceAdapter(
        IOpenAIClient openAIClient,
        ILogger<InvestmentAIServiceAdapter>? logger = null)
    {
        _openAIClient = openAIClient;
        _logger = logger;
    }

    public async Task<AIInvestmentAnalysis> AnalyzeAssetAsync(
        string symbol,
        List<MarketDataPoint> historicalData,
        MarketQuote currentQuote,
        List<MarketNews> recentNews,
        RiskLevel userRiskProfile,
        CancellationToken cancellationToken = default)
    {
        var prompt = BuildAssetAnalysisPrompt(symbol, historicalData, currentQuote, recentNews, userRiskProfile);

        var response = await _openAIClient.GetChatCompletionAsync(
            "Eres un analista financiero experto con experiencia en análisis técnico, fundamental y sentimiento de mercado. " +
            "Proporcionas recomendaciones de inversión basadas en datos. Respondes SIEMPRE en formato JSON.",
            prompt,
            cancellationToken);

        return ParseAnalysisResponse(response, currentQuote.Price);
    }

    public async Task<PortfolioAnalysis> AnalyzePortfolioAsync(
        List<PortfolioPositionData> positions,
        RiskLevel riskProfile,
        decimal totalCapital,
        CancellationToken cancellationToken = default)
    {
        var prompt = BuildPortfolioAnalysisPrompt(positions, riskProfile, totalCapital);

        var response = await _openAIClient.GetChatCompletionAsync(
            "Eres un gestor de carteras experto que analiza portfolios de inversión y sugiere rebalanceos. " +
            "Respondes SIEMPRE en formato JSON.",
            prompt,
            cancellationToken);

        return ParsePortfolioResponse(response, positions);
    }

    public async Task<MarketDailySummary> GenerateDailySummaryAsync(
        List<MarketQuote> topMovers,
        List<MarketNews> topNews,
        RiskLevel userRiskProfile,
        CancellationToken cancellationToken = default)
    {
        var prompt = BuildDailySummaryPrompt(topMovers, topNews, userRiskProfile);

        var response = await _openAIClient.GetChatCompletionAsync(
            "Eres un analista de mercados financieros que genera resúmenes diarios concisos y accionables. " +
            "Respondes SIEMPRE en formato JSON.",
            prompt,
            cancellationToken);

        return ParseDailySummaryResponse(response);
    }

    private static string BuildAssetAnalysisPrompt(
        string symbol, List<MarketDataPoint> historicalData,
        MarketQuote currentQuote, List<MarketNews> news, RiskLevel riskProfile)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"Analiza el activo {symbol} y genera una recomendación de inversión.");
        sb.AppendLine();
        sb.AppendLine("## Datos actuales:");
        sb.AppendLine($"- Precio: {currentQuote.Price}");
        sb.AppendLine($"- Cambio: {currentQuote.Change} ({currentQuote.ChangePercent}%)");
        sb.AppendLine($"- Volumen: {currentQuote.Volume}");
        sb.AppendLine($"- Market Cap: {currentQuote.MarketCap}");
        sb.AppendLine($"- P/E Ratio: {currentQuote.PERatio}");
        sb.AppendLine($"- Dividend Yield: {currentQuote.DividendYield}");
        sb.AppendLine($"- High 52 semanas: {currentQuote.High52Week}");
        sb.AppendLine($"- Low 52 semanas: {currentQuote.Low52Week}");
        sb.AppendLine();

        if (historicalData.Count > 0)
        {
            sb.AppendLine("## Datos históricos (últimos 30 días):");
            foreach (var point in historicalData.TakeLast(30))
            {
                sb.AppendLine($"  {point.Date:yyyy-MM-dd}: O={point.Open} H={point.High} L={point.Low} C={point.Close} V={point.Volume}");
            }
            sb.AppendLine();
        }

        if (news.Count > 0)
        {
            sb.AppendLine("## Noticias recientes:");
            foreach (var n in news.Take(5))
            {
                sb.AppendLine($"  - [{n.Sentiment}] {n.Title} ({n.Source}, {n.PublishedAt:yyyy-MM-dd})");
                sb.AppendLine($"    {n.Summary}");
            }
            sb.AppendLine();
        }

        sb.AppendLine($"## Perfil de riesgo del usuario: {riskProfile}");
        sb.AppendLine();
        sb.AppendLine("Responde en JSON con este formato exacto:");
        sb.AppendLine("""
        {
          "action": "StrongBuy|Buy|Hold|Sell|StrongSell",
          "confidenceScore": 0.0-1.0,
          "targetPrice": number|null,
          "stopLoss": number|null,
          "risk": "VeryLow|Low|Medium|High|VeryHigh",
          "rationale": "explicación detallada",
          "technicalAnalysis": "análisis técnico",
          "fundamentalAnalysis": "análisis fundamental",
          "sentiment": "VeryBearish|Bearish|Neutral|Bullish|VeryBullish",
          "timeHorizon": "corto|medio|largo plazo",
          "expectedReturn": number|null
        }
        """);

        return sb.ToString();
    }

    private static string BuildPortfolioAnalysisPrompt(
        List<PortfolioPositionData> positions, RiskLevel riskProfile, decimal totalCapital)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Analiza este portfolio de inversión y sugiere rebalanceos:");
        sb.AppendLine();
        sb.AppendLine($"Capital total: {totalCapital} EUR");
        sb.AppendLine($"Perfil de riesgo: {riskProfile}");
        sb.AppendLine();
        sb.AppendLine("## Posiciones:");
        foreach (var pos in positions)
        {
            var returnPct = pos.BuyPrice != 0 ? (pos.CurrentPrice - pos.BuyPrice) / pos.BuyPrice * 100 : 0;
            sb.AppendLine($"  - {pos.Symbol} ({pos.Name}): {pos.Quantity} uds @ {pos.BuyPrice} -> {pos.CurrentPrice} ({returnPct:F1}%) | {pos.AllocationPercent:F1}%");
        }
        sb.AppendLine();
        sb.AppendLine("Responde en JSON con este formato:");
        sb.AppendLine("""
        {
          "riskAssessment": "evaluación del riesgo del portfolio",
          "diversificationScore": "puntuación de diversificación: Excelente|Buena|Mejorable|Pobre",
          "suggestedActions": [{"symbol": "...", "action": "Comprar|Vender|Mantener|Reducir|Ampliar", "suggestedAllocation": number, "reason": "..."}],
          "summary": "resumen ejecutivo"
        }
        """);

        return sb.ToString();
    }

    private static string BuildDailySummaryPrompt(
        List<MarketQuote> topMovers, List<MarketNews> topNews, RiskLevel riskProfile)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Genera un resumen de mercado diario:");
        sb.AppendLine();
        sb.AppendLine("## Principales índices:");
        foreach (var q in topMovers)
        {
            sb.AppendLine($"  - {q.Symbol}: {q.Price} ({q.ChangePercent:+0.00;-0.00}%)");
        }
        sb.AppendLine();
        sb.AppendLine("## Noticias principales:");
        foreach (var n in topNews.Take(5))
        {
            sb.AppendLine($"  - {n.Title} ({n.Source})");
        }
        sb.AppendLine();
        sb.AppendLine($"Perfil de riesgo del usuario: {riskProfile}");
        sb.AppendLine();
        sb.AppendLine("Responde en JSON:");
        sb.AppendLine("""
        {
          "marketOverview": "resumen general del mercado",
          "overallSentiment": "VeryBearish|Bearish|Neutral|Bullish|VeryBullish",
          "topOpportunities": ["oportunidad 1", "oportunidad 2"],
          "topRisks": ["riesgo 1", "riesgo 2"],
          "keyEvents": ["evento 1", "evento 2"],
          "recommendation": "recomendación general"
        }
        """);

        return sb.ToString();
    }

    private AIInvestmentAnalysis ParseAnalysisResponse(string response, decimal currentPrice)
    {
        try
        {
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
                response = response[jsonStart..(jsonEnd + 1)];

            var json = JsonSerializer.Deserialize<JsonElement>(response);

            return new AIInvestmentAnalysis(
                Action: Enum.TryParse<RecommendationAction>(GetStringValue(json, "action"), true, out var action) ? action : RecommendationAction.Hold,
                ConfidenceScore: GetDecimalValue(json, "confidenceScore"),
                TargetPrice: GetNullableDecimal(json, "targetPrice"),
                StopLoss: GetNullableDecimal(json, "stopLoss"),
                Risk: Enum.TryParse<RiskLevel>(GetStringValue(json, "risk"), true, out var risk) ? risk : RiskLevel.Medium,
                Rationale: GetStringValue(json, "rationale") ?? "Sin análisis disponible.",
                TechnicalAnalysis: GetStringValue(json, "technicalAnalysis") ?? "",
                FundamentalAnalysis: GetStringValue(json, "fundamentalAnalysis") ?? "",
                Sentiment: Enum.TryParse<MarketSentiment>(GetStringValue(json, "sentiment"), true, out var sentiment) ? sentiment : MarketSentiment.Neutral,
                TimeHorizon: GetStringValue(json, "timeHorizon") ?? "medio plazo",
                ExpectedReturn: GetNullableDecimal(json, "expectedReturn"));
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error parseando respuesta de análisis IA");
            return new AIInvestmentAnalysis(
                RecommendationAction.Hold, 0.5m, null, null,
                RiskLevel.Medium, response, "", "",
                MarketSentiment.Neutral, "medio plazo", null);
        }
    }

    private PortfolioAnalysis ParsePortfolioResponse(string response, List<PortfolioPositionData> positions)
    {
        try
        {
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
                response = response[jsonStart..(jsonEnd + 1)];

            var json = JsonSerializer.Deserialize<JsonElement>(response);
            var totalValue = positions.Sum(p => p.Quantity * p.CurrentPrice);
            var totalCost = positions.Sum(p => p.Quantity * p.BuyPrice);

            var actions = new List<RebalanceAction>();
            if (json.TryGetProperty("suggestedActions", out var actionsArray))
            {
                foreach (var a in actionsArray.EnumerateArray())
                {
                    actions.Add(new RebalanceAction(
                        GetStringValue(a, "symbol") ?? "",
                        GetStringValue(a, "action") ?? "",
                        GetNullableDecimal(a, "suggestedAllocation"),
                        GetStringValue(a, "reason") ?? ""));
                }
            }

            return new PortfolioAnalysis(
                TotalValue: totalValue,
                TotalReturn: totalValue - totalCost,
                TotalReturnPercent: totalCost != 0 ? (totalValue - totalCost) / totalCost * 100 : 0,
                RiskAssessment: GetStringValue(json, "riskAssessment") ?? "",
                DiversificationScore: GetStringValue(json, "diversificationScore") ?? "",
                SuggestedActions: actions,
                Summary: GetStringValue(json, "summary") ?? "");
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error parseando respuesta de análisis de portfolio");
            var totalValue = positions.Sum(p => p.Quantity * p.CurrentPrice);
            var totalCost = positions.Sum(p => p.Quantity * p.BuyPrice);
            return new PortfolioAnalysis(totalValue, totalValue - totalCost,
                totalCost != 0 ? (totalValue - totalCost) / totalCost * 100 : 0,
                "No disponible", "No disponible", new List<RebalanceAction>(), response);
        }
    }

    private MarketDailySummary ParseDailySummaryResponse(string response)
    {
        try
        {
            var jsonStart = response.IndexOf('{');
            var jsonEnd = response.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
                response = response[jsonStart..(jsonEnd + 1)];

            var json = JsonSerializer.Deserialize<JsonElement>(response);

            return new MarketDailySummary(
                MarketOverview: GetStringValue(json, "marketOverview") ?? "",
                OverallSentiment: Enum.TryParse<MarketSentiment>(GetStringValue(json, "overallSentiment"), true, out var s) ? s : MarketSentiment.Neutral,
                TopOpportunities: GetStringArray(json, "topOpportunities"),
                TopRisks: GetStringArray(json, "topRisks"),
                KeyEvents: GetStringArray(json, "keyEvents"),
                Recommendation: GetStringValue(json, "recommendation") ?? "");
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "Error parseando resumen diario");
            return new MarketDailySummary("", MarketSentiment.Neutral,
                new List<string>(), new List<string>(), new List<string>(), response);
        }
    }

    private static string? GetStringValue(JsonElement json, string property)
    {
        return json.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString() : null;
    }

    private static decimal GetDecimalValue(JsonElement json, string property)
    {
        if (json.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number)
            return value.GetDecimal();
        return 0;
    }

    private static decimal? GetNullableDecimal(JsonElement json, string property)
    {
        if (json.TryGetProperty(property, out var value))
        {
            if (value.ValueKind == JsonValueKind.Number)
                return value.GetDecimal();
        }
        return null;
    }

    private static List<string> GetStringArray(JsonElement json, string property)
    {
        var list = new List<string>();
        if (json.TryGetProperty(property, out var array) && array.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in array.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                    list.Add(item.GetString() ?? "");
            }
        }
        return list;
    }
}
