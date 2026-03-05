namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Representa la cartera de inversiones del usuario.
/// Contiene las posiciones actuales y el historial.
/// </summary>
public class Portfolio
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public RiskLevel RiskProfile { get; private set; }
    public decimal InitialCapital { get; private set; }
    public string Currency { get; private set; } = "EUR";
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<PortfolioPosition> _positions = new();
    public IReadOnlyCollection<PortfolioPosition> Positions => _positions.AsReadOnly();

    private Portfolio() { } // EF Core

    public Portfolio(
        string name,
        RiskLevel riskProfile,
        decimal initialCapital,
        string currency = "EUR",
        string? description = null)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        RiskProfile = riskProfile;
        InitialCapital = initialCapital;
        Currency = currency;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddPosition(PortfolioPosition position)
    {
        if (_positions.Any(p => p.AssetId == position.AssetId && p.IsOpen))
            throw new InvalidOperationException($"Ya existe una posición abierta para este activo.");

        _positions.Add(position);
        UpdatedAt = DateTime.UtcNow;
    }

    public void ClosePosition(Guid positionId, decimal sellPrice)
    {
        var position = _positions.FirstOrDefault(p => p.Id == positionId)
            ?? throw new InvalidOperationException("Posición no encontrada.");

        position.Close(sellPrice);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateRiskProfile(RiskLevel riskLevel)
    {
        RiskProfile = riskLevel;
        UpdatedAt = DateTime.UtcNow;
    }

    public decimal TotalInvested => _positions.Where(p => p.IsOpen).Sum(p => p.Quantity * p.BuyPrice);
    public decimal CurrentValue(Func<Guid, decimal> getCurrentPrice) =>
        _positions.Where(p => p.IsOpen).Sum(p => p.Quantity * getCurrentPrice(p.AssetId));
}
