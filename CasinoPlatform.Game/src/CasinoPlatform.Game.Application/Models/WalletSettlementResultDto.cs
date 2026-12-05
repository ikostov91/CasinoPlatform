namespace CasinoPlatform.Game.Application.Models;

public class WalletSettlementResultDto
{
    public Guid PlayerId { get; set; }

    public decimal Balance { get; set; }

    public bool IsRejected { get; set; }

    public string RejectionReason { get; set; } = default!;
}
