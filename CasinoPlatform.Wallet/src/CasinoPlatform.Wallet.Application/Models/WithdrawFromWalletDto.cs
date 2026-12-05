namespace CasinoPlatform.Wallet.Application.Models;

public class WithdrawFromWalletDto
{
    public Guid PlayerId { get; set; }

    public decimal Amount { get; set; }

    public Guid OperationId { get; set; }
}
