namespace FriendPeanut.Domain.Catalog;

public sealed class RetiredCode
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public DateTime RetiredAtUtc { get; private set; }

    private RetiredCode() { }

    public RetiredCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Retired code cannot be empty.", nameof(code));
        Id = Guid.NewGuid();
        Code = code.Trim().ToUpperInvariant();
        RetiredAtUtc = DateTime.UtcNow;
    }
}