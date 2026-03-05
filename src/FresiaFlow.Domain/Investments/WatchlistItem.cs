namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Elemento individual de una watchlist.
/// </summary>
public class WatchlistItem
{
    public Guid Id { get; private set; }
    public Guid WatchlistId { get; private set; }
    public Guid AssetId { get; private set; }
    public string? Notes { get; private set; }
    public decimal? AlertPriceAbove { get; private set; }
    public decimal? AlertPriceBelow { get; private set; }
    public DateTime AddedAt { get; private set; }

    private WatchlistItem() { } // EF Core

    public WatchlistItem(Guid watchlistId, Guid assetId, string? notes = null)
    {
        Id = Guid.NewGuid();
        WatchlistId = watchlistId;
        AssetId = assetId;
        Notes = notes;
        AddedAt = DateTime.UtcNow;
    }

    public void SetPriceAlerts(decimal? above, decimal? below)
    {
        AlertPriceAbove = above;
        AlertPriceBelow = below;
    }
}
