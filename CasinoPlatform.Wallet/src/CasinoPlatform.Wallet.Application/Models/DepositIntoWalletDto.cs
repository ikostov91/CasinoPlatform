namespace CasinoPlatform.Wallet.Application.Models;

public class DepositIntoWalletDto
{
    public Guid PlayerId { get; set; }

    public decimal Amount { get; set; }

    public Guid OperationId { get; set; }
}
