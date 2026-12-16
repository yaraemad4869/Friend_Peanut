namespace FriendPeanut.Domain.Agriculture;

public enum AgriculturalStageType { Harvest = 0, Fertilizer = 1, Seed = 2, Pesticide = 3, Fuel = 4, Labor = 5, Equipment = 6, Other = 7 }

public sealed class AgriculturalEntry
{
    public Guid Id { get; private set; }
    public Guid SeasonId { get; private set; }
    public Guid? BayftId { get; private set; }
    public AgriculturalStageType StageType { get; private set; }
    public DateOnly OccurredOn { get; private set; }
    public string? Description { get; private set; }
    public Guid? ContractorId { get; private set; }
    public decimal? Quantity { get; private set; }
    public string? UnitCode { get; private set; }
    public Guid? ItemId { get; private set; }
    public long Version { get; private set; }

    private AgriculturalEntry() { }

    public AgriculturalEntry(Guid seasonId, Guid? bayftId, AgriculturalStageType stageType, DateOnly occurredOn, string? description)
    {
        if (seasonId == Guid.Empty) throw new ArgumentException("Season ID is required.", nameof(seasonId));

        Id = Guid.NewGuid();
        SeasonId = seasonId;
        BayftId = bayftId;
        StageType = stageType;
        OccurredOn = occurredOn;
        Description = description?.Trim();
        Version = 1;
    }

    public void RecordQuantity(decimal quantity, string unitCode)
    {
        if (quantity < 0) throw new ArgumentException("Quantity cannot be negative.", nameof(quantity));
        if (string.IsNullOrWhiteSpace(unitCode)) throw new ArgumentException("Unit code is required.", nameof(unitCode));
        Quantity = Math.Round(quantity, 3, MidpointRounding.AwayFromZero);
        UnitCode = unitCode.Trim().ToUpperInvariant();
        Version++;
    }
}