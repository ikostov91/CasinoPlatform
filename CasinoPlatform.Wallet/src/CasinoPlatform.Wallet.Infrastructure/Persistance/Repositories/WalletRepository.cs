namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;

using Application.Exceptions;
using Application.Interfaces;
using CasinoPlatform.Wallet.Domain.Entities;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Extensions;
using Microsoft.EntityFrameworkCore;

internal class WalletRepository(WalletDbContext dbContext) : IWalletRepository
{
    public async Task<Wallet> AddAsync(Wallet wallet, CancellationToken ct)
    {
        try
        {
            await dbContext.Wallets.AddAsync(wallet, ct);
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.IsDuplicatePlayerId())
        {
            throw new WalletAlreadyCreatedException(wallet.PlayerId);
        }

        return wallet;
    }

    public Task<Wallet?> GetAsync(Guid playerId, CancellationToken ct)
    {
        return dbContext.Wallets.SingleOrDefaultAsync(x => x.PlayerId == playerId, ct);
    }

    public async Task UpdateAsync(Wallet wallet, CancellationToken ct)
    {
        dbContext.Wallets.Update(wallet);

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.IsDuplicateOperationId())
        {
            var operationId = GetDuplicateOperationId(wallet);
            throw new DuplicateOperationException(operationId!.Value);
        }
    }

    private Guid? GetDuplicateOperationId(Wallet wallet)
    {
        return dbContext.ChangeTracker
            .Entries<WalletTransaction>()
            .Where(x => x.State == EntityState.Added && x.Entity.WalletId == wallet.Id)
            .Select(x => (Guid?)x.Entity.OperationId)
            .FirstOrDefault();
    }
}
