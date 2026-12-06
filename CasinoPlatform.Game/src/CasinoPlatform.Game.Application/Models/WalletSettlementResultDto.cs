using CasinoPlatform.Game.Domain.Enums;

namespace CasinoPlatform.Game.Application.Models;

public class WalletSettlementResultDto
{
    public Guid PlayerId { get; set; }

    public decimal Balance { get; set; }

    public bool IsRejected { get; set; }

    public SettlementOutcome? RejectionReason { get; set; }

    public static WalletSettlementResultDto Rejected(Guid playerId, SettlementOutcome? outcome = null)
    {
        return new WalletSettlementResultDto
        {
            PlayerId = playerId,
            IsRejected = true,
            RejectionReason = outcome
        };
    }
}
