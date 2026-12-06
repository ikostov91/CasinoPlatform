namespace CasinoPlatform.Game.Application.Services;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Interfaces.ExternalServices;
using CasinoPlatform.Game.Application.Mapping;
using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;
using CasinoPlatform.Game.Domain.Enums;
using CasinoPlatform.Game.Domain.Extensions;
using Microsoft.Extensions.Logging;

public class GameRoundService(
    IGameRoundRepository roundRepository,
    IGameEngine gameEngine,
    IWalletClient walletClient,
    ILogger<GameRoundService> logger) : IGameRoundService
{
    public async Task<RoundResultDto> PlayRoundAsync(PlayRoundDto dto, CancellationToken ct)
    {
        var existingRound = await roundRepository.GetByOperationIdAsync(dto.OperationId, ct);
        if (existingRound is { Status: RoundStatus.Completed or RoundStatus.Rejected })
        {
            logger.LogWarning("Round with operationId {OperationId} has already been completed or rejected.", dto.OperationId);
            return existingRound.ToDto();
        }

        GameRound round;
        if (existingRound is { Status: RoundStatus.Pending })
        {
            round = existingRound;
        }
        else
        {
            var gameResult = gameEngine.Run(dto.BetAmount);

            round = new GameRound
            {
                PlayerId = dto.PlayerId,
                OperationId = dto.OperationId,
                Outcome = RoundOutcome.FromGameResult(gameResult.Outcome),
                BetAmount = dto.BetAmount,
                Status = RoundStatus.Pending,
                WinAmount = gameResult.WinAmount
            };

            if (round.Id != default)
                await roundRepository.UpdateAsync(round, ct);
            else
                await roundRepository.AddAsync(round, ct);
        }

        var settlementResult = await walletClient.SettleRoundAsync(round, ct);

        if (settlementResult is null)
        {
            return round.ToDto();
        }

        if (settlementResult.IsRejected)
        {
            logger.LogWarning(
                "Round with operationId {OperationId} was rejected by the wallet service. Reason: {RejectionReason}.",
                dto.OperationId,
                settlementResult.RejectionReason);
            round.Status = RoundStatus.Rejected;
            round.Outcome = RoundOutcome.Void;
        }
        else
        {
            round.Status = RoundStatus.Completed;
        }

        round.BalanceAfter = settlementResult.Balance;

        await roundRepository.UpdateAsync(round, ct);

        return round.ToDto();
    }
}
