namespace FriendPeanut.Domain.Inventory;

public enum DocumentStatus { Draft = 0, Submitted = 1, Approved = 2, Posted = 3, Rejected = 4, Cancelled = 5, Reversed = 6 }

public enum StockOperationType
{
    OpeningBalance = 0, PurchaseReceipt = 1, HarvestReceipt = 2, ProductionReceipt = 3, SalesReturn = 4, OtherReceipt = 5,
    ManufacturingIssue = 10, AgriculturalIssue = 11, SalesIssue = 12, PurchaseReturn = 13, OtherIssue = 14
}