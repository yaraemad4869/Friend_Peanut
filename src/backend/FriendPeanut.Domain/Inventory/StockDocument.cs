namespace FriendPeanut.Domain.Inventory;

public sealed class StockDocument
{
    public Guid Id { get; private set; }
    public string Number { get; private set; } = string.Empty;
    public Guid WarehouseId { get; private set; }
    public StockOperationType OperationType { get; private set; }
    public DocumentStatus Status { get; private set; }
    public DateTime BusinessDate { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public DateTime? PostedAtUtc { get; private set; }
    public Guid? PostedByUserId { get; private set; }
    public Guid? PostingBatchId { get; private set; }
    public Guid? SourceAggregateId { get; private set; }
    public string? Notes { get; private set; }
    public long Version { get; private set; }

    private StockDocument() { }

    public StockDocument(Guid id, string number, Guid warehouseId, StockOperationType operationType, DateTime businessDate, Guid createdByUserId, string? notes = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Document ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Document number is required.", nameof(number));
        if (warehouseId == Guid.Empty) throw new ArgumentException("Warehouse ID is required.", nameof(warehouseId));
        if (createdByUserId == Guid.Empty) throw new ArgumentException("Created by user ID is required.", nameof(createdByUserId));

        Id = id;
        Number = number.Trim();
        WarehouseId = warehouseId;
        OperationType = operationType;
        Status = DocumentStatus.Draft;
        BusinessDate = businessDate;
        CreatedAtUtc = DateTime.UtcNow;
        CreatedByUserId = createdByUserId;
        Notes = notes?.Trim();
        Version = 1;
    }

    public void Submit()
    {
        if (Status != DocumentStatus.Draft) throw new InvalidOperationException($"Cannot submit document in {Status} status.");
        Status = DocumentStatus.Submitted;
        Version++;
    }

    public void Approve()
    {
        if (Status != DocumentStatus.Submitted) throw new InvalidOperationException($"Cannot approve document in {Status} status.");
        Status = DocumentStatus.Approved;
        Version++;
    }

    public void Reject()
    {
        if (Status != DocumentStatus.Submitted) throw new InvalidOperationException($"Cannot reject document in {Status} status.");
        Status = DocumentStatus.Rejected;
        Version++;
    }

    public void Cancel()
    {
        if (Status == DocumentStatus.Posted) throw new InvalidOperationException("Cannot cancel a posted document. Use reversal instead.");
        if (Status == DocumentStatus.Cancelled || Status == DocumentStatus.Reversed) throw new InvalidOperationException($"Document is already {Status}.");
        Status = DocumentStatus.Cancelled;
        Version++;
    }

    public void MarkAsPosted(Guid postedByUserId, Guid postingBatchId)
    {
        if (Status != DocumentStatus.Approved) throw new InvalidOperationException($"Cannot post document in {Status} status. Must be Approved.");
        if (postedByUserId == Guid.Empty) throw new ArgumentException("Posted by user ID is required.", nameof(postedByUserId));
        if (postingBatchId == Guid.Empty) throw new ArgumentException("Posting batch ID is required.", nameof(postingBatchId));

        Status = DocumentStatus.Posted;
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = postedByUserId;
        PostingBatchId = postingBatchId;
        Version++;
    }

    public void MarkAsReversed()
    {
        if (Status != DocumentStatus.Posted) throw new InvalidOperationException("Only posted documents can be reversed.");
        Status = DocumentStatus.Reversed;
        Version++;
    }
}