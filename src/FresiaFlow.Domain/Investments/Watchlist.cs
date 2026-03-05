namespace FresiaFlow.Domain.Investments;

/// <summary>
/// Lista de seguimiento de activos del usuario.
/// </summary>
public class Watchlist
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private readonly List<WatchlistItem> _items = new();
    public IReadOnlyCollection<WatchlistItem> Items => _items.AsReadOnly();

    private Watchlist() { } // EF Core

    public Watchlist(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddAsset(Guid assetId, string? notes = null)
    {
        if (_items.Any(i => i.AssetId == assetId))
            return;

        _items.Add(new WatchlistItem(Id, assetId, notes));
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveAsset(Guid assetId)
    {
        var item = _items.FirstOrDefault(i => i.AssetId == assetId);
        if (item != null)
        {
            _items.Remove(item);
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
