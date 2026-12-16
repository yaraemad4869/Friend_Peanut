using FriendPeanut.Domain.Inventory;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Inventory;

public class StockBalanceTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesBalance()
    {
        var balance = new StockBalance(Guid.NewGuid(), Guid.NewGuid(), null, 100m);
        Assert.Equal(100m, balance.QuantityOnHand);
    }

    [Fact]
    public void Constructor_NegativeInitial_Throws()
    {
        Assert.Throws<ArgumentException>(() => new StockBalance(Guid.NewGuid(), Guid.NewGuid(), null, -10m));
    }

    [Fact]
    public void ApplyDelta_Positive_IncreasesBalance()
    {
        var balance = new StockBalance(Guid.NewGuid(), Guid.NewGuid(), null, 100m);
        balance.ApplyDelta(50m);
        Assert.Equal(150m, balance.QuantityOnHand);
    }

    [Fact]
    public void ApplyDelta_Negative_DecreasesBalance()
    {
        var balance = new StockBalance(Guid.NewGuid(), Guid.NewGuid(), null, 100m);
        balance.ApplyDelta(-30m);
        Assert.Equal(70m, balance.QuantityOnHand);
    }

    [Fact]
    public void ApplyDelta_ExceedsAvailable_Throws()
    {
        var balance = new StockBalance(Guid.NewGuid(), Guid.NewGuid(), null, 10m);
        Assert.Throws<InvalidOperationException>(() => balance.ApplyDelta(-20m));
    }
}