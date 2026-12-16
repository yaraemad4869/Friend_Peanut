namespace FriendPeanut.Domain.Agriculture;

public sealed class Bayft
{
    public Guid Id { get; private set; }
    public Guid SeasonId { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public decimal? Area { get; private set; }
    public string? AreaUnit { get; private set; }
    public bool IsActive { get; private set; }

    private Bayft() { }

    public Bayft(Guid id, Guid seasonId, string code, string name, decimal? area = null, string? areaUnit = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Bayft ID cannot be empty.", nameof(id));
        if (seasonId == Guid.Empty) throw new ArgumentException("Season ID is required.", nameof(seasonId));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Bayft code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Bayft name is required.", nameof(name));

        Id = id;
        SeasonId = seasonId;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Area = area;
        AreaUnit = areaUnit?.Trim();
        IsActive = true;
    }
}