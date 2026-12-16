namespace FriendPeanut.Domain.Manufacturing;

public enum ProductionLineKind { Input, Output, Waste, Loss }

public sealed class ProductionLine
{
    public Guid Id { get; private set; }
    public Guid ProductionOrderId { get; private set; }
    public Guid ItemId { get; private set; }
    public ProductionLineKind Kind { get; private set; }
    public decimal Quantity { get; private set; }
    public string UnitCode { get; private set; } = string.Empty;
    public int Ordinal { get; private set; }

    private ProductionLine() { }

    public ProductionLine(Guid productionOrderId, Guid itemId, ProductionLineKind kind, decimal quantity, string unitCode, int ordinal)
    {
        if (productionOrderId == Guid.Empty) throw new ArgumentException("Production order ID is required.", nameof(productionOrderId));
        if (itemId == Guid.Empty) throw new ArgumentException("Item ID is required.", nameof(itemId));
        if (quantity < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        if (string.IsNullOrWhiteSpace(unitCode)) throw new ArgumentException("Unit code is required.", nameof(unitCode));

        Id = Guid.NewGuid();
        ProductionOrderId = productionOrderId;
        ItemId = itemId;
        Kind = kind;
        Quantity = Math.Round(quantity, 3, MidpointRounding.AwayFromZero);
        UnitCode = unitCode.Trim().ToUpperInvariant();
        Ordinal = ordinal;
    }
}