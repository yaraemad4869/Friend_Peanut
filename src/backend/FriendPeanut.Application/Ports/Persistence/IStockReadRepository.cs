namespace FriendPeanut.Application.Ports.Persistence;

public record StockBalanceView(Guid WarehouseId, Guid ItemId, Guid? LotId, decimal QuantityOnHand, string UnitCode);

public interface IStockReadRepository
{
    Task<IReadOnlyList<StockBalanceView>> GetBalancesAsync(IReadOnlyList<Guid> warehouseIds, CancellationToken ct);
    Task<StockBalanceView?> GetBalanceAsync(Guid warehouseId, Guid itemId, Guid? lotId, CancellationToken ct);
}