using CasinoPlatform.Game.Domain.Enums;

namespace CasinoPlatform.Game.Domain.Extensions;

public static class RoundOutcomeExtensions
{
    extension(RoundOutcome)
    {
        public static RoundOutcome FromGameResult(GameResult gameResult) => gameResult switch
        {
            GameResult.Win => RoundOutcome.Win,
            GameResult.Loss => RoundOutcome.Loss,
            _ => throw new ArgumentOutOfRangeException(nameof(gameResult), gameResult, "Unsupported game result.")
        };
    }
}
