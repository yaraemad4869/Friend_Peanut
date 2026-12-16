namespace FriendPeanut.Domain.Catalog;

public enum Dimension { Mass = 0, Volume = 1, Count = 2 }

public sealed class Unit
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public Dimension Dimension { get; private set; }
    public decimal BaseConversionFactor { get; private set; }
    public bool IsActive { get; private set; }

    private Unit() { }

    public Unit(Guid id, string code, string name, Dimension dimension, decimal baseConversionFactor)
    {
        if (id == Guid.Empty) throw new ArgumentException("Unit ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Unit code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Unit name is required.", nameof(name));
        if (baseConversionFactor <= 0) throw new ArgumentException("Conversion factor must be positive.", nameof(baseConversionFactor));

        Id = id;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        Dimension = dimension;
        BaseConversionFactor = Math.Round(baseConversionFactor, 6, MidpointRounding.AwayFromZero);
        IsActive = true;
    }

    public decimal ConvertToBase(decimal quantity)
    {
        if (quantity < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        return Math.Round(quantity * BaseConversionFactor, 3, MidpointRounding.AwayFromZero);
    }
}