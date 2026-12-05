using CasinoPlatform.Game.Domain.Enums;

namespace CasinoPlatform.Game.Domain.Entities;

public class GameRound
{
    public Guid Id { get; set; }

    public Guid PlayerId { get; set; }

    public Guid RoundId { get; set; }

    public RoundStatus Status { get; set; }
}
