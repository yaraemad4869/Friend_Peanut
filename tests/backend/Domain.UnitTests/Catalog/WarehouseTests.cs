using FriendPeanut.Domain.Catalog;
using Xunit;
namespace FriendPeanut.Domain.UnitTests.Catalog;
public class WarehouseTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesWarehouse()
    {
        var wh = new Warehouse(Guid.NewGuid(), "RM", "مخزن الخام");
        Assert.Equal("RM", wh.Code);
        Assert.True(wh.IsActive);
    }
    [Fact]
    public void Deactivate_SetsInactive()
    {
        var wh = new Warehouse(Guid.NewGuid(), "RM", "مخزن الخام");
        wh.Deactivate();
        Assert.False(wh.IsActive);
    }
}