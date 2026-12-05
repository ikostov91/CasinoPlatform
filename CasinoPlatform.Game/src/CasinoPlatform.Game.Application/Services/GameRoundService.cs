namespace CasinoPlatform.Game.Application.Services;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Interfaces.ExternalServices;
using CasinoPlatform.Game.Application.Mapping;
using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;
using CasinoPlatform.Game.Domain.Enums;
using CasinoPlatform.Game.Domain.Extensions;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

public class GameRoundService(
    IGameRoundRepository roundRepository,
    IGameEngine gameEngine,
    IWalletClient walletClient,
    ILogger<GameRoundService> logger) : IGameRoundService
{
    private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> Locks = new();

    public async Task<RoundResultDto> PlayRoundAsync(PlayRoundDto dto, CancellationToken ct)
    {
        var existingRound = await roundRepository.GetByOperationIdAsync(dto.OperationId, ct);
        if (existingRound is { Status: RoundStatus.Completed or RoundStatus.Rejected })
        {
            logger.LogWarning("Round with operationId {OperationId} has already been completed or rejected.", dto.OperationId);
            return existingRound.ToDto();
        }

        var semaphoreLock = Locks.GetOrAdd(dto.OperationId, new SemaphoreSlim(1, 1));
        await semaphoreLock.WaitAsync(ct);

        try
        {
            GameRound round;
            if (existingRound is { Status: RoundStatus.Pending })
            {
                round = existingRound;
            }
            else
            {
                round = new GameRound
                {
                    PlayerId = dto.PlayerId,
                    OperationId = dto.OperationId,
                    BetAmount = dto.BetAmount,
                    Status = RoundStatus.Pending
                };

                var gameResult = gameEngine.Run(round.BetAmount);

                round.Outcome = RoundOutcome.FromGameResult(gameResult.Outcome);
                round.Status = RoundStatus.Pending;
                round.BetAmount = dto.BetAmount;
                round.WinAmount = gameResult.WinAmount;

                if (round.Id != default)
                    await roundRepository.AddAsync(round, ct);
                else
                    await roundRepository.UpdateAsync(round, ct);
            }

            var settlementResult = await walletClient.SettleRoundAsync(round, ct);
            round.BalanceAfter = settlementResult!.Balance;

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
            }
            else
            {
                round.Status = RoundStatus.Completed;
            }

            round.BalanceAfter = settlementResult.Balance;

            await roundRepository.UpdateAsync(round, ct);

            return round.ToDto();
        }
        finally
        {
            semaphoreLock.Release();
        }
    }

    private static GameRound GetCurrentRound(PlayRoundDto dto, GameRound? existingRound)
    {
        GameRound round;
        if (existingRound is { Status: RoundStatus.Pending })
        {
            round = existingRound;
        }
        else
        {
            round = new GameRound
            {
                PlayerId = dto.PlayerId,
                OperationId = dto.OperationId,
                BetAmount = dto.BetAmount,
                Status = RoundStatus.Pending
            };
        }

        return round;
    }
}
