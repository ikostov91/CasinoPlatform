using CasinoPlatform.Game.Domain.Enums;

namespace CasinoPlatform.Game.Domain.Entities;

public class GameRound
{
    public Guid Id { get; set; }

    public Guid PlayerId { get; set; }

    public Guid OperationId { get; set; }

    public decimal BetAmount { get; set; }

    public decimal WinAmount { get; set; }

    public decimal? BalanceAfter { get; set; }

    public RoundStatus Status { get; set; }

    public RoundOutcome? Outcome { get; set; }

    public uint RowVersion { get; set; }
}
