using FriendPeanut.Domain.Common.ValueObjects;
namespace FriendPeanut.Application.Ports.Persistence;
public interface IStockPostingService
{
    Task<Guid> PostAsync(Guid documentId, Guid actorId, string idempotencyKey, CancellationToken ct);
}