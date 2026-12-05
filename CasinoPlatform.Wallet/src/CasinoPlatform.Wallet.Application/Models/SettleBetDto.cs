namespace CasinoPlatform.Wallet.Application.Models;

public class SettleBetDto
{
    public Guid PlayerId { get; set; }

    public decimal BetAmount { get; set; }

    public decimal WinAmount { get; set; }

    public Guid OperationId { get; set; }
}
