namespace CasinoPlatform.Wallet.Application.Services;

using CasinoPlatform.Wallet.Application.Constants;
using CasinoPlatform.Wallet.Application.Exceptions;
using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Application.Models;
using Medallion.Threading;

public sealed class LockedWalletService(
    IWalletService inner,
    IDistributedLockProvider distributedLockProvider) : IWalletService
{
    public async Task<WalletDto?> GetAsync(Guid playerId, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.Wallet(playerId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(playerId) :
            await inner.GetAsync(playerId, ct);
    }

    public async Task<WalletDto> CreateAsync(CreateWalletDto dto, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.Wallet(dto.PlayerId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(dto.PlayerId) :
            await inner.CreateAsync(dto, ct);
    }

    public async Task<WalletDto> DepositAsync(DepositIntoWalletDto dto, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.Wallet(dto.OperationId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(dto.PlayerId) :
            await inner.DepositAsync(dto, ct);
    }

    public async Task<WalletDto> WithdrawAsync(WithdrawFromWalletDto dto, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.Wallet(dto.OperationId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(dto.PlayerId) :
            await inner.WithdrawAsync(dto, ct);
    }

    public async Task<WalletDto> SettleBetAsync(SettleBetDto dto, CancellationToken ct)
    {
        await using IDistributedSynchronizationHandle? distributedLock = await distributedLockProvider
            .TryAcquireLockAsync(LockKeys.Wallet(dto.OperationId), cancellationToken: ct);

        return distributedLock is null ?
            throw new OperationInProgressException(dto.PlayerId) :
            await inner.SettleBetAsync(dto, ct);
    }
}
