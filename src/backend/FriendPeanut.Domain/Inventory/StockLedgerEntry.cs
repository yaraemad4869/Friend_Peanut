namespace FriendPeanut.Domain.Inventory;

public sealed class StockLedgerEntry
{
    public Guid Id { get; private set; }
    public Guid PostingBatchId { get; private set; }
    public Guid WarehouseId { get; private set; }
    public Guid ItemId { get; private set; }
    public Guid? LotId { get; private set; }
    public decimal QuantityDelta { get; private set; }
    public string UnitCode { get; private set; } = string.Empty;
    public DateTime OccurredAtUtc { get; private set; }

    private StockLedgerEntry() { }

    public StockLedgerEntry(Guid postingBatchId, Guid warehouseId, Guid itemId, Guid? lotId, decimal quantityDelta, string unitCode, DateTime occurredAtUtc)
    {
        if (postingBatchId == Guid.Empty) throw new ArgumentException("Posting batch ID is required.", nameof(postingBatchId));
        if (warehouseId == Guid.Empty) throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));
        if (itemId == Guid.Empty) throw new ArgumentException("Item ID is required.", nameof(itemId));
        if (quantityDelta == 0) throw new ArgumentException("Quantity delta cannot be zero.", nameof(quantityDelta));
        if (string.IsNullOrWhiteSpace(unitCode)) throw new ArgumentException("Unit code is required.", nameof(unitCode));

        Id = Guid.NewGuid();
        PostingBatchId = postingBatchId;
        WarehouseId = warehouseId;
        ItemId = itemId;
        LotId = lotId;
        QuantityDelta = Math.Round(quantityDelta, 3, MidpointRounding.AwayFromZero);
        UnitCode = unitCode.Trim().ToUpperInvariant();
        OccurredAtUtc = occurredAtUtc;
    }
}