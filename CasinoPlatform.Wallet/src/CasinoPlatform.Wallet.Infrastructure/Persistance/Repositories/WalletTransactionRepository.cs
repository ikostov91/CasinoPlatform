namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;

using Application.Interfaces;
using CasinoPlatform.Wallet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

internal class WalletTransactionRepository(WalletDbContext dbContext) : IWalletTransactionRepository
{
    public Task<WalletTransaction?> GetByOperationIdAsync(Guid operationId, CancellationToken ct)
    {
        return dbContext.WalletTransactions
            .AsNoTracking()
            .Include(x => x.Wallet)
            .SingleOrDefaultAsync(x => x.OperationId == operationId, ct);
    }
}
