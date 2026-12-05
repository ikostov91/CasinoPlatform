namespace CasinoPlatform.Game.Application.Models;

public class PlayGameRoundDto
{
    public Guid PlayerId { get; set; }

    public Guid RoundId { get; set; }

    public decimal BetAmount { get; set; }
}
