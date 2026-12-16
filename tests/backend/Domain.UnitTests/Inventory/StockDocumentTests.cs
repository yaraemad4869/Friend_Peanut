using FriendPeanut.Domain.Inventory;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Inventory;

public class StockDocumentTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesDraftDocument()
    {
        var doc = new StockDocument(Guid.NewGuid(), "DOC-001", Guid.NewGuid(), StockOperationType.PurchaseReceipt, DateTime.UtcNow, Guid.NewGuid());
        Assert.Equal(DocumentStatus.Draft, doc.Status);
    }

    [Fact]
    public void Submit_FromDraft_ChangesToSubmitted()
    {
        var doc = CreateDraftDocument();
        doc.Submit();
        Assert.Equal(DocumentStatus.Submitted, doc.Status);
    }

    [Fact]
    public void Submit_FromNonDraft_Throws()
    {
        var doc = CreateDraftDocument();
        doc.Submit();
        Assert.Throws<InvalidOperationException>(() => doc.Submit());
    }

    [Fact]
    public void Approve_FromSubmitted_ChangesToApproved()
    {
        var doc = CreateDraftDocument();
        doc.Submit();
        doc.Approve();
        Assert.Equal(DocumentStatus.Approved, doc.Status);
    }

    [Fact]
    public void MarkAsPosted_FromApproved_ChangesToPosted()
    {
        var doc = CreateDraftDocument();
        doc.Submit();
        doc.Approve();
        doc.MarkAsPosted(Guid.NewGuid(), Guid.NewGuid());
        Assert.Equal(DocumentStatus.Posted, doc.Status);
    }

    [Fact]
    public void Cancel_FromPosted_Throws()
    {
        var doc = CreateDraftDocument();
        doc.Submit();
        doc.Approve();
        doc.MarkAsPosted(Guid.NewGuid(), Guid.NewGuid());
        Assert.Throws<InvalidOperationException>(() => doc.Cancel());
    }

    private StockDocument CreateDraftDocument()
    {
        return new StockDocument(Guid.NewGuid(), "DOC-001", Guid.NewGuid(), StockOperationType.PurchaseReceipt, DateTime.UtcNow, Guid.NewGuid());
    }
}