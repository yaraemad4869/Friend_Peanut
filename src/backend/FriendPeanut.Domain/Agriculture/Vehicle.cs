namespace FriendPeanut.Domain.Agriculture;

public sealed class Vehicle
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string PlateNumber { get; private set; } = string.Empty;
    public string? DriverName { get; private set; }
    public bool IsActive { get; private set; }

    private Vehicle() { }

    public Vehicle(Guid id, string name, string plateNumber, string? driverName = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Vehicle ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Vehicle name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(plateNumber)) throw new ArgumentException("Plate number is required.", nameof(plateNumber));

        Id = id;
        Name = name.Trim();
        PlateNumber = plateNumber.Trim();
        DriverName = driverName?.Trim();
        IsActive = true;
    }
}