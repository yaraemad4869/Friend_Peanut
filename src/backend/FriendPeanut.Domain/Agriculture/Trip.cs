namespace FriendPeanut.Domain.Agriculture;

public sealed class Trip
{
    public Guid Id { get; private set; }
    public Guid VehicleId { get; private set; }
    public Guid SeasonId { get; private set; }
    public string Origin { get; private set; } = string.Empty;
    public string Destination { get; private set; } = string.Empty;
    public string? LoadDescription { get; private set; }
    public decimal Cost { get; private set; }
    public DateOnly TripDate { get; private set; }

    private Trip() { }

    public Trip(Guid id, Guid vehicleId, Guid seasonId, string origin, string destination, DateOnly tripDate, decimal cost, string? loadDescription = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Trip ID cannot be empty.", nameof(id));
        if (vehicleId == Guid.Empty) throw new ArgumentException("Vehicle ID is required.", nameof(vehicleId));
        if (seasonId == Guid.Empty) throw new ArgumentException("Season ID is required.", nameof(seasonId));
        if (string.IsNullOrWhiteSpace(origin)) throw new ArgumentException("Origin is required.", nameof(origin));
        if (string.IsNullOrWhiteSpace(destination)) throw new ArgumentException("Destination is required.", nameof(destination));
        if (cost < 0) throw new ArgumentException("Cost cannot be negative.", nameof(cost));

        Id = id;
        VehicleId = vehicleId;
        SeasonId = seasonId;
        Origin = origin.Trim();
        Destination = destination.Trim();
        TripDate = tripDate;
        Cost = Math.Round(cost, 2, MidpointRounding.AwayFromZero);
        LoadDescription = loadDescription?.Trim();
    }
}