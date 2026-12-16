namespace FriendPeanut.Domain.Agriculture;

public enum SeasonStatus { Planned, Active, Closed }

public sealed class Season
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }
    public SeasonStatus Status { get; private set; }
    public long Version { get; private set; }

    private Season() { }

    public Season(Guid id, string code, string name, DateOnly startDate)
    {
        if (id == Guid.Empty) throw new ArgumentException("Season ID cannot be empty.", nameof(id));
        if (string.IsNullOrWhiteSpace(code)) throw new ArgumentException("Season code is required.", nameof(code));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Season name is required.", nameof(name));

        Id = id;
        Code = code.Trim().ToUpperInvariant();
        Name = name.Trim();
        StartDate = startDate;
        Status = SeasonStatus.Planned;
        Version = 1;
    }

    public void Activate()
    {
        if (Status != SeasonStatus.Planned)
            throw new InvalidOperationException($"Cannot activate season in {Status} status.");
        Status = SeasonStatus.Active;
        Version++;
    }

    public void Close(DateOnly endDate)
    {
        if (Status != SeasonStatus.Active)
            throw new InvalidOperationException($"Cannot close season in {Status} status.");
        if (endDate < StartDate)
            throw new ArgumentException("End date cannot be before start date.", nameof(endDate));
        EndDate = endDate;
        Status = SeasonStatus.Closed;
        Version++;
    }
}