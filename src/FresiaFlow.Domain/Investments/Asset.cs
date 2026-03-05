namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Representa un activo financiero (acción, ETF, fondo, bono, cripto, etc.)
/// </summary>
public class Asset
{
    public Guid Id { get; private set; }
    public string Symbol { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public AssetType Type { get; private set; }
    public string Exchange { get; private set; } = string.Empty;
    public string Currency { get; private set; } = string.Empty;
    public string? Sector { get; private set; }
    public string? Country { get; private set; }
    public string? Isin { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Asset() { } // EF Core

    public Asset(
        string symbol,
        string name,
        AssetType type,
        string exchange,
        string currency,
        string? sector = null,
        string? country = null,
        string? isin = null)
    {
        Id = Guid.NewGuid();
        Symbol = symbol;
        Name = name;
        Type = type;
        Exchange = exchange;
        Currency = currency;
        Sector = sector;
        Country = country;
        Isin = isin;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateInfo(string name, string? sector, string? country)
    {
        Name = name;
        Sector = sector;
        Country = country;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }
}
