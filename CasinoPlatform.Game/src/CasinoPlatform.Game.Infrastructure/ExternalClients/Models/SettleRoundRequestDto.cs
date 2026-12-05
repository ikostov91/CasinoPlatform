namespace CasinoPlatform.Game.Infrastructure.ExternalClients.Models;

internal class SettleRoundRequestDto
{
    public Guid PlayerId { get; set; }

    public decimal BetAmount { get; set; }

    public decimal WinAmount { get; set; }

    public Guid OperationId { get; set; }
}
