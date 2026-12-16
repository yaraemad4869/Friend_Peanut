namespace FriendPeanut.Domain.Agriculture;

public enum ContractorKind { Equipment, Labor }

public sealed class Contractor
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public ContractorKind Kind { get; private set; }
    public string? Phone { get; private set; }
    public bool IsActive { get; private set; }

    private Contractor() { }

    public Contractor(Guid id, string name, ContractorKind kind, string? phone = null)
    {
        if (id == Guid.Empty) throw new ArgumentException("Contractor ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Contractor name is required.", nameof(name));

        Id = id;
        Name = name.Trim();
        Kind = kind;
        Phone = phone?.Trim();
        IsActive = true;
    }
}