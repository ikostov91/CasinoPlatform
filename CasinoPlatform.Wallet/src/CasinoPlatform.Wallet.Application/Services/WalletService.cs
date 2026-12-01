namespace CasinoPlatform.Wallet.Application.Services;

using Interfaces;
using Mapping;
using Models;

public class WalletService(IWalletRepository walletRepository) : IWalletService
{
    public async Task<WalletDto> CreateAsync(CreateWalletDto request, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task<WalletDto?> GetAsync(Guid playerId, CancellationToken ct)
    {
        var wallet = await walletRepository.GetAsync(playerId, ct);
        if (wallet is null)
        {
            // TODO log
            return null;
        }

        return wallet.ToDto();
    }

    public async Task DepositAsync(Guid playerId, decimal amount, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

    public async Task SettleBetAsync(Guid playerId, decimal amount, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task WithdrawAsync(Guid playerId, decimal amount, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }
}
