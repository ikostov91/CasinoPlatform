namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;

using Application.Interfaces;
using CasinoPlatform.Wallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

internal class WalletRepository(WalletDbContext dbContext) : IWalletRepository
{
    public async Task<Wallet> AddAsync(Wallet wallet, CancellationToken ct)
    {
        await dbContext.Wallets.AddAsync(wallet, ct);
        await dbContext.SaveChangesAsync(ct);

        return wallet;
    }

    public Task<Wallet?> GetAsync(Guid playerId, CancellationToken ct)
    {
        return dbContext.Wallets.SingleOrDefaultAsync(x => x.PlayerId == playerId, ct);
    }

    public async Task UpdateAsync(Wallet wallet, CancellationToken ct)
    {
        dbContext.Wallets.Update(wallet);
        await dbContext.SaveChangesAsync(ct);
    }
}
