using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;

namespace CasinoPlatform.Game.Application.Mapping;

public static class GameRoundMapping
{
    public static RoundResultDto ToDto(this GameRound round)
    {
        return new RoundResultDto
        {
            RoundId = round.Id,
            OperationId = round.OperationId,
            Status = round.Status.ToString(),
            Outcome = round.Outcome.ToString() ?? string.Empty,
            BetAmount = round.BetAmount,
            WinAmount = round.WinAmount,
        };
    }
}
