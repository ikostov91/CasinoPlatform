namespace CasinoPlatform.Wallet.Application.Services;

using Exceptions;
using Interfaces;
using Mapping;
using Microsoft.Extensions.Logging;
using Models;
using Domain.Entities;
using CasinoPlatform.Wallet.Domain.Enums;

public class WalletService(
    IWalletRepository walletRepository,
    IWalletTransactionRepository walletTransactionRepository,
    ILogger<WalletService> logger) : IWalletService
{
    public async Task<WalletDto> CreateAsync(CreateWalletDto request, CancellationToken ct)
    {
        var wallet = new Wallet
        {
            PlayerId = request.PlayerId,
            Balance = 0m
        };

        var createdWallet = await walletRepository.AddAsync(wallet, ct);

        return createdWallet.ToDto();
    }

    public async Task<WalletDto?> GetAsync(Guid playerId, CancellationToken ct)
    {
        var wallet = await walletRepository.GetAsync(playerId, ct);
        if (wallet is null)
        {
            logger.LogWarning("Wallet not found for playerId: {PlayerId}", playerId);
            return null;
        }

        return wallet.ToDto();
    }

    public async Task<WalletDto> DepositAsync(DepositIntoWalletDto dto, CancellationToken ct)
    {
        var existingTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
        if (existingTransaction is not null)
        {
            return existingTransaction.ToWalletDto();
        }

        var wallet = await walletRepository.GetAsync(dto.PlayerId, ct);
        if (wallet is null)
        {
            logger.LogError("Deposit failed. Wallet not found for playerId: {PlayerId}", dto.PlayerId);
            throw new WalletNotFoundException(dto.PlayerId);
        }

        var oldBalance = wallet.Balance;
        var newBalance = oldBalance + dto.Amount;
        wallet.Balance = newBalance;

        var transaction = new WalletTransaction
        {
            WalletId = wallet.Id,
            OperationId = dto.OperationId,
            Type = TransactionType.Deposit,
            Amount = dto.Amount,
            BalanceBefore = oldBalance,
            BalanceAfter = newBalance
        };

        wallet.Transactions.Add(transaction);

        try
        {
            await walletRepository.UpdateAsync(wallet, ct);
        }
        catch (DuplicateOperationException)
        {
            var processedTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
            if (processedTransaction is null)
            {
                throw;
            }

            return processedTransaction.ToWalletDto();
        }

        return wallet.ToDto();
    }

    public async Task<WalletDto> WithdrawAsync(WithdrawFromWalletDto dto, CancellationToken ct = default)
    {
        var existingTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
        if (existingTransaction is not null)
        {
            return existingTransaction.ToWalletDto();
        }

        var wallet = await walletRepository.GetAsync(dto.PlayerId, ct);
        if (wallet is null)
        {
            logger.LogError("Withdrawal failed. Wallet not found for playerId: {PlayerId}", dto.PlayerId);
            throw new WalletNotFoundException(dto.PlayerId);
        }

        if (wallet.Balance < dto.Amount)
        {
            logger.LogError("Withdrawal failed. Insufficient balance for playerId: {PlayerId}", dto.PlayerId);
            throw new InsufficientBalanceException(dto.PlayerId, dto.Amount, wallet.Balance);
        }
        
        var oldBalance = wallet.Balance;
        var newBalance = oldBalance - dto.Amount;
        wallet.Balance = newBalance;

        var transaction = new WalletTransaction
        {
            WalletId = wallet.Id,
            OperationId = dto.OperationId,
            Type = TransactionType.Withdrawal,
            Amount = dto.Amount,
            BalanceBefore = oldBalance,
            BalanceAfter = newBalance
        };

        wallet.Transactions.Add(transaction);

        try
        {
            await walletRepository.UpdateAsync(wallet, ct);
        }
        catch (DuplicateOperationException)
        {
            var processedTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
            if (processedTransaction is null)
            {
                throw;
            }

            return processedTransaction.ToWalletDto();
        }
        
        return wallet.ToDto();
    }

    public async Task<WalletDto> SettleBetAsync(SettleBetDto dto, CancellationToken ct = default)
    {
        var existingTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
        if (existingTransaction is not null)
        {
            return existingTransaction.ToWalletDto();
        }

        var wallet = await walletRepository.GetAsync(dto.PlayerId, ct);
        if (wallet is null)
        {
            logger.LogError("Bet settlement failed. Wallet not found for playerId: {PlayerId}", dto.PlayerId);
            throw new WalletNotFoundException(dto.PlayerId);
        }

        if (wallet.Balance <= 0)
        {
            logger.LogError("Bet settlement failed. Insufficient balance for playerId: {PlayerId}", dto.PlayerId);
            throw new InsufficientBalanceException(dto.PlayerId, dto.BetAmount, wallet.Balance);
        }

        var oldBalance = wallet.Balance;
        var newBalance = oldBalance - dto.BetAmount + dto.WinAmount;

        if (newBalance < 0)
        {
            logger.LogError("Bet settlement failed. Insufficient balance for playerId: {PlayerId}", dto.PlayerId);
            throw new InsufficientBalanceException(dto.PlayerId, dto.BetAmount - dto.WinAmount, wallet.Balance);
        }

        wallet.Balance = newBalance;

        var transaction = new WalletTransaction
        {
            WalletId = wallet.Id,
            OperationId = dto.OperationId,
            Type = TransactionType.BetSettlement,
            Amount = dto.WinAmount - dto.BetAmount,
            BalanceBefore = oldBalance,
            BalanceAfter = newBalance
        };

        wallet.Transactions.Add(transaction);

        try
        {
            await walletRepository.UpdateAsync(wallet, ct);
        }
        catch (DuplicateOperationException)
        {
            var processedTransaction = await walletTransactionRepository.GetByOperationIdAsync(dto.OperationId, ct);
            if (processedTransaction is null)
            {
                throw;
            }

            return processedTransaction.ToWalletDto();
        }

        return wallet.ToDto();
    }
}
