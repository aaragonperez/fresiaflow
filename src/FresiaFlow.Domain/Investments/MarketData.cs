namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Datos de mercado de un activo en un momento dado (precio, volumen, etc.)
/// </summary>
public class MarketData
{
    public Guid Id { get; private set; }
    public Guid AssetId { get; private set; }
    public DateTime Date { get; private set; }
    public decimal Open { get; private set; }
    public decimal High { get; private set; }
    public decimal Low { get; private set; }
    public decimal Close { get; private set; }
    public decimal AdjustedClose { get; private set; }
    public long Volume { get; private set; }
    public decimal? MarketCap { get; private set; }
    public decimal? PERatio { get; private set; }
    public decimal? DividendYield { get; private set; }
    public DateTime FetchedAt { get; private set; }

    private MarketData() { } // EF Core

    public MarketData(
        Guid assetId,
        DateTime date,
        decimal open,
        decimal high,
        decimal low,
        decimal close,
        decimal adjustedClose,
        long volume,
        decimal? marketCap = null,
        decimal? peRatio = null,
        decimal? dividendYield = null)
    {
        Id = Guid.NewGuid();
        AssetId = assetId;
        Date = date;
        Open = open;
        High = high;
        Low = low;
        Close = close;
        AdjustedClose = adjustedClose;
        Volume = volume;
        MarketCap = marketCap;
        PERatio = peRatio;
        DividendYield = dividendYield;
        FetchedAt = DateTime.UtcNow;
    }

    public decimal ChangePercent => Open != 0 ? (Close - Open) / Open * 100 : 0;
    public bool IsGreen => Close >= Open;
}
