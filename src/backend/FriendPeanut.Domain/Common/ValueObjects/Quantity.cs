namespace FriendPeanut.Domain.Common.ValueObjects;

public sealed record Quantity
{
    public decimal Value { get; }
    public string UnitCode { get; }

    public Quantity(decimal value, string unitCode)
    {
        if (value < 0) throw new System.ArgumentException("Quantity cannot be negative.", nameof(value));
        if (string.IsNullOrWhiteSpace(unitCode)) throw new System.ArgumentException("Unit code is required.", nameof(unitCode));

        Value = System.Math.Round(value, 3, System.MidpointRounding.AwayFromZero);
        UnitCode = unitCode.Trim().ToUpperInvariant();
    }

    public Quantity Add(Quantity other)
    {
        if (this.UnitCode != other.UnitCode)
            throw new System.InvalidOperationException($"Cannot add quantities of different units: {this.UnitCode} vs {other.UnitCode}");
        return new Quantity(this.Value + other.Value, this.UnitCode);
    }

    public Quantity Subtract(Quantity other)
    {
        if (this.UnitCode != other.UnitCode)
            throw new System.InvalidOperationException($"Cannot subtract quantities of different units: {this.UnitCode} vs {other.UnitCode}");
        return new Quantity(this.Value - other.Value, this.UnitCode);
    }

    public bool IsZero => Value == 0;
    public bool IsPositive => Value > 0;
    public override string ToString() => $"{Value:0.000} {UnitCode}";
}