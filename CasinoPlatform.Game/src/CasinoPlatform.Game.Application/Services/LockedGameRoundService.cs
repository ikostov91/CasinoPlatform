namespace CasinoPlatform.Game.Application.Services;

using CasinoPlatform.Game.Application.Constants;
using CasinoPlatform.Game.Application.Exceptions;
using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Models;
using Medallion.Threading;

public sealed class LockedGameRoundService(
    IGameRoundService inner,
    IDistributedLockProvider distributedLockProvider) : IGameRoundService
{
    public async Task<RoundResultDto> PlayRoundAsync(PlayRoundDto dto, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.GameRound(dto.OperationId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(dto.OperationId) :
            await inner.PlayRoundAsync(dto, ct);
    }
}
