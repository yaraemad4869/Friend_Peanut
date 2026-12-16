namespace FriendPeanut.Domain.Catalog;

public enum RunKind { Internal = 0, Resort = 1, External = 2 }

public sealed class RunDefinition
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public Guid FactoryId { get; private set; }
    public Guid? AllowedInputItemId { get; private set; }
    public RunKind Kind { get; private set; }
    public int Version { get; private set; }
    public bool IsActive { get; private set; }

    private RunDefinition() { }

    public RunDefinition(Guid id, string code, Guid factoryId, Guid? allowedInputItemId, RunKind kind)
    {
        if (id == Guid.Empty) throw new ArgumentException("Run definition ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Run code is required.", nameof(code));
        if (factoryId == Guid.Empty) throw new ArgumentException("Factory ID is required.", nameof(factoryId));

        Id = id;
        Code = code.Trim().ToLowerInvariant();
        FactoryId = factoryId;
        AllowedInputItemId = allowedInputItemId;
        Kind = kind;
        Version = 1;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}