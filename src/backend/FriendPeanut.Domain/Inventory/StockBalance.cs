namespace FriendPeanut.Domain.Inventory;

public sealed class StockBalance
{
    public Guid Id { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid ItemId { get; private set; }
    public Guid? LotId { get; private set; }
    public decimal QuantityOnHand { get; private set; }
    public long Version { get; private set; }

    private StockBalance() { }

    public StockBalance(Guid warehouseId, Guid itemId, Guid? lotId, decimal initialQuantity = 0)
    {
        if (warehouseId == Guid.Empty) throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));
        if (itemId == Guid.Empty) throw new ArgumentException("Item ID is required.", nameof(itemId));
        if (initialQuantity < 0) throw new ArgumentException("Initial quantity cannot be negative.", nameof(initialQuantity));

        Id = Guid.NewGuid();
        WarehouseId = warehouseId;
        ItemId = itemId;
        LotId = lotId;
        QuantityOnHand = Math.Round(initialQuantity, 3, MidpointRounding.AwayFromZero);
        Version = 1;
    }

    public void ApplyDelta(decimal delta)
    {
        if (delta == 0) throw new ArgumentException("Delta cannot be zero.", nameof(delta));
        var next = Math.Round(QuantityOnHand + delta, 3, MidpointRounding.AwayFromZero);
        if (next < 0) throw new InvalidOperationException($"Balance cannot become negative. Current: {QuantityOnHand}, Delta: {delta}");
        QuantityOnHand = next;
        Version++;
    }
}