using FriendPeanut.Domain.Agriculture;
using Xunit;

namespace FriendPeanut.Domain.UnitTests.Agriculture;

public class SeasonTests
{
    [Fact]
    public void Constructor_ValidInput_CreatesPlannedSeason()
    {
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        Assert.Equal(SeasonStatus.Planned, season.Status);
    }

    [Fact]
    public void Activate_FromPlanned_ChangesToActive()
    {
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        season.Activate();
        Assert.Equal(SeasonStatus.Active, season.Status);
    }

    [Fact]
    public void Close_FromActive_SetsEndDate()
    {
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        season.Activate();
        season.Close(new DateOnly(2027, 3, 31));
        Assert.Equal(SeasonStatus.Closed, season.Status);
    }

    [Fact]
    public void Close_EndBeforeStart_Throws()
    {
        var season = new Season(Guid.NewGuid(), "S2026", "موسم 2026", new DateOnly(2026, 4, 1));
        season.Activate();
        Assert.Throws<ArgumentException>(() => season.Close(new DateOnly(2026, 1, 1)));
    }
}