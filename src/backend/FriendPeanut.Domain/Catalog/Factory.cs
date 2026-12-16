namespace FriendPeanut.Domain.Catalog;

public enum DifferenceKind { Waste = 0, Loss = 1 }

public sealed class Factory
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public DifferenceKind DifferenceKind { get; private set; }
    public Guid OutputWarehouseId { get; private set; }
    public bool IsActive { get; private set; }
    public long Version { get; private set; }

    private Factory() { }

    public Factory(Guid id, string code, string name, DifferenceKind differenceKind, Guid outputWarehouseId)
    {
        if (id == Guid.Empty) throw new ArgumentException("Factory ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Factory code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Factory name is required.", nameof(name));
        if (outputWarehouseId == Guid.Empty) throw new ArgumentException("Output warehouse ID is required.", nameof(outputWarehouseId));

        Id = id;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        DifferenceKind = differenceKind;
        OutputWarehouseId = outputWarehouseId;
        IsActive = true;
        Version = 1;
    }

    public void Deactivate()
    {
        IsActive = false;
        Version++;
    }
}