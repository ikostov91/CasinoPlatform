namespace CasinoPlatform.Wallet.Application.Services;

using Interfaces;
using Mapping;
using Microsoft.Extensions.Logging;
using Models;
using Domain.Entities;

public class WalletService(
    IWalletRepository walletRepository,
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

    public async Task DepositAsync(Guid playerId, decimal amount, CancellationToken ct)
    {
        var wallet = await walletRepository.GetAsync(playerId, ct);
        if (wallet is null)
        {
            logger.LogError("Deposit failed. Wallet not found for playerId: {PlayerId}", playerId);
            throw new InvalidOperationException("Wallet not found");
        }

        throw new NotImplementedException();
    }

    public async Task SettleBetAsync(Guid playerId, decimal amount, CancellationToken ct = default)
    {
        var wallet = await walletRepository.GetAsync(playerId, ct);
        if (wallet is null)
        {
            logger.LogError("Bet settlement failed. Wallet not found for playerId: {PlayerId}", playerId);
            throw new InvalidOperationException("Wallet not found");
        }

        throw new NotImplementedException();
    }

    public async Task WithdrawAsync(Guid playerId, decimal amount, CancellationToken ct = default)
    {
        var wallet = await walletRepository.GetAsync(playerId, ct);
        if (wallet is null)
        {
            logger.LogError("Withdrawal failed. Wallet not found for playerId: {PlayerId}", playerId);
            throw new InvalidOperationException("Wallet not found");
        }
        throw new NotImplementedException();
    }
}
