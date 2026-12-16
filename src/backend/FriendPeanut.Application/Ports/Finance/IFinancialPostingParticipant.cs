namespace FriendPeanut.Application.Ports.Finance;

public interface IFinancialPostingParticipant
{
    Task ParticipateAsync(Guid stockPostingBatchId, CancellationToken ct);
}