namespace FriendPeanut.Domain.Inventory;

public sealed class PostingBatch
{
    public Guid Id { get; private set; }
    public Guid SourceDocumentId { get; private set; }
    public DateTime PostedAtUtc { get; private set; }
    public Guid PostedByUserId { get; private set; }
    public string IdempotencyKey { get; private set; } = string.Empty;
    public Guid? ReversalOfBatchId { get; private set; }

    private PostingBatch() { }

    public PostingBatch(Guid sourceDocumentId, Guid postedByUserId, string idempotencyKey, Guid? reversalOfBatchId = null)
    {
        if (sourceDocumentId == Guid.Empty) throw new ArgumentException("Source document ID is required.", nameof(sourceDocumentId));
        if (postedByUserId == Guid.Empty) throw new ArgumentException("Posted by user ID is required.", nameof(postedByUserId));
        if (string.IsNullOrWhiteSpace(idempotencyKey)) throw new ArgumentException("Idempotency key is required.", nameof(idempotencyKey));

        Id = Guid.NewGuid();
        SourceDocumentId = sourceDocumentId;
        PostedAtUtc = DateTime.UtcNow;
        PostedByUserId = postedByUserId;
        IdempotencyKey = idempotencyKey.Trim();
        ReversalOfBatchId = reversalOfBatchId;
    }
}