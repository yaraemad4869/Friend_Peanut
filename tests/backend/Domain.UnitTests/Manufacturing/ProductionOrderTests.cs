using FriendPeanut.Domain.Manufacturing;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Manufacturing;

public class ProductionOrderTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesRunningOrder()
    {
        var order = new ProductionOrder(Guid.NewGuid(), "T-001", Guid.NewGuid(), Guid.NewGuid(), null);
        Assert.Equal(ProductionOrderStatus.Running, order.Status);
        Assert.Equal(1, order.Version);
    }

    [Fact]
    public void Complete_OutputsExceedInputs_Throws()
    {
        var order = new ProductionOrder(Guid.NewGuid(), "T-001", Guid.NewGuid(), Guid.NewGuid(), null);
        Assert.Throws<InvalidOperationException>(() => order.Complete(10, 15));
    }

    [Fact]
    public void Complete_ValidMasses_SetsDifference()
    {
        var order = new ProductionOrder(Guid.NewGuid(), "T-001", Guid.NewGuid(), Guid.NewGuid(), null);
        order.Complete(100, 95);
        Assert.Equal(5, order.DifferenceMass);
        Assert.Equal(ProductionOrderStatus.Completed, order.Status);
    }

    [Fact]
    public void Complete_FromNonRunning_Throws()
    {
        var order = new ProductionOrder(Guid.NewGuid(), "T-001", Guid.NewGuid(), Guid.NewGuid(), null);
        order.Complete(100, 95);
        Assert.Throws<InvalidOperationException>(() => order.Complete(100, 90));
    }

    [Fact]
    public void Cancel_FromRunning_SetsCancelled()
    {
        var order = new ProductionOrder(Guid.NewGuid(), "T-001", Guid.NewGuid(), Guid.NewGuid(), null);
        order.Cancel();
        Assert.Equal(ProductionOrderStatus.Cancelled, order.Status);
    }
}