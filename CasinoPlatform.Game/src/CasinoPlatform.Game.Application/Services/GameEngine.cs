namespace CasinoPlatform.Game.Application.Services;

using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Enums;
using Interfaces;

public sealed class GameEngine(
    IRandomNumberGenerator randomGenerator,
    IPayoutMultiplier payoutMultiplier) : IGameEngine
{
    public GameResultDto Run(decimal betAmount)
    {
        var randomNumber = randomGenerator.GenerateRandomNumber(0, 100);

        var multiplier = payoutMultiplier.GenerateMultiplier(randomNumber);

        bool isLoss = randomNumber < 50;

        return new GameResultDto
        {
            Outcome = isLoss ? GameResult.Loss : GameResult.Win,
            Multiplier = multiplier,
            WinAmount = isLoss ? 0 : betAmount * (decimal)multiplier,
        };
    }
}
