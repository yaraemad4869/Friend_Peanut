using FriendPeanut.Domain.Common.ValueObjects;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Common;

public class QuantityTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesQuantity()
    {
        var qty = new Quantity(10.5m, "KG");
        Assert.Equal(10.5m, qty.Value);
        Assert.Equal("KG", qty.UnitCode);
    }

    [Fact]
    public void Constructor_NegativeValue_Throws()
    {
        Assert.Throws<System.ArgumentException>(() => new Quantity(-5m, "KG"));
    }

    [Fact]
    public void Constructor_EmptyUnit_Throws()
    {
        Assert.Throws<System.ArgumentException>(() => new Quantity(10m, ""));
    }

    [Fact]
    public void Constructor_NormalizesUnitCode()
    {
        var qty = new Quantity(10m, "  kg  ");
        Assert.Equal("KG", qty.UnitCode);
    }

    [Fact]
    public void Constructor_RoundsTo3Decimals()
    {
        var qty = new Quantity(10.12345m, "KG");
        Assert.Equal(10.123m, qty.Value);
    }

    [Fact]
    public void Add_SameUnit_ReturnsSum()
    {
        var q1 = new Quantity(10m, "KG");
        var q2 = new Quantity(5m, "KG");
        var result = q1.Add(q2);
        Assert.Equal(15m, result.Value);
        Assert.Equal("KG", result.UnitCode);
    }

    [Fact]
    public void Add_DifferentUnits_Throws()
    {
        var q1 = new Quantity(10m, "KG");
        var q2 = new Quantity(5m, "L");
        Assert.Throws<System.InvalidOperationException>(() => q1.Add(q2));
    }

    [Fact]
    public void Subtract_ValidInput_ReturnsDifference()
    {
        var q1 = new Quantity(10m, "KG");
        var q2 = new Quantity(3m, "KG");
        var result = q1.Subtract(q2);
        Assert.Equal(7m, result.Value);
    }
}