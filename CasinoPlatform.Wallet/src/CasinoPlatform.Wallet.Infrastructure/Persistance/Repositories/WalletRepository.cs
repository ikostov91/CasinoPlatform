namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;

using Application.Interfaces;
using CasinoPlatform.Wallet.Domain.Entities;

public class WalletRepository : IWalletRepository
{
    public Task<Wallet?> GetAsync(Guid playerId, CancellationToken ct)
    {
        return Task.FromResult(new Wallet())!;
    }
}
