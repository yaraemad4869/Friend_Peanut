namespace FriendPeanut.Application.Ports.Identity;
public interface ICurrentUser
{
    Guid UserId { get; }
    IReadOnlyList<Guid> AllowedWarehouseIds { get; }
}