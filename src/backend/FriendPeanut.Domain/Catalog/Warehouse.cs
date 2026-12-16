namespace FriendPeanut.Domain.Catalog;
public sealed class Warehouse
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public long Version { get; private set; }
    private Warehouse() { }
    public Warehouse(Guid id, string code, string name)
    {
        Id = id; Code = code.Trim().ToUpperInvariant(); Name = name.Trim(); IsActive = true; Version = 1;
    }
    public void Deactivate() { IsActive = false; Version++; }
}