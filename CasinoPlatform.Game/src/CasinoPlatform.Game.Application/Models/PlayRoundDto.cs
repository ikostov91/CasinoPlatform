namespace CasinoPlatform.Game.Application.Models;

public class PlayRoundDto
{
    public Guid PlayerId { get; set; }

    public Guid OperationId { get; set; }

    public decimal BetAmount { get; set; }
}
