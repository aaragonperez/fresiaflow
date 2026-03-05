namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Posición individual dentro de un portfolio (compra de un activo).
/// </summary>
public class PortfolioPosition
{
    public Guid Id { get; private set; }
    public Guid PortfolioId { get; private set; }
    public Guid AssetId { get; private set; }
    public decimal Quantity { get; private set; }
    public decimal BuyPrice { get; private set; }
    public decimal? SellPrice { get; private set; }
    public DateTime BuyDate { get; private set; }
    public DateTime? SellDate { get; private set; }
    public bool IsOpen { get; private set; }
    public string? Notes { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private PortfolioPosition() { } // EF Core

    public PortfolioPosition(
        Guid portfolioId,
        Guid assetId,
        decimal quantity,
        decimal buyPrice,
        DateTime buyDate,
        string? notes = null)
    {
        Id = Guid.NewGuid();
        PortfolioId = portfolioId;
        AssetId = assetId;
        Quantity = quantity;
        BuyPrice = buyPrice;
        BuyDate = buyDate;
        Notes = notes;
        IsOpen = true;
        CreatedAt = DateTime.UtcNow;
    }

    public void Close(decimal sellPrice)
    {
        if (!IsOpen)
            throw new InvalidOperationException("La posición ya está cerrada.");

        SellPrice = sellPrice;
        SellDate = DateTime.UtcNow;
        IsOpen = false;
    }

    public decimal InvestedAmount => Quantity * BuyPrice;
    public decimal? ProfitLoss => SellPrice.HasValue ? (SellPrice.Value - BuyPrice) * Quantity : null;
    public decimal? ProfitLossPercent => SellPrice.HasValue && BuyPrice != 0
        ? (SellPrice.Value - BuyPrice) / BuyPrice * 100
        : null;
}
