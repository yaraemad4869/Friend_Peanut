namespace FriendPeanut.Domain.Catalog;
public sealed class Item
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string BaseUnitCode { get; private set; } = string.Empty;
    public bool IsActive { get; private set; }
    public bool IsRetired { get; private set; }
    public long Version { get; private set; }
    private Item() { }
    public Item(Guid id, string code, string name, string baseUnitCode)
    {
        Id = id; Code = code.Trim().ToUpperInvariant(); Name = name.Trim();
        BaseUnitCode = baseUnitCode.Trim().ToUpperInvariant(); IsActive = true; IsRetired = false; Version = 1;
    }
    public void Retire() { IsRetired = true; IsActive = false; Version++; }
}