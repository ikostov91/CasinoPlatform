namespace CasinoPlatform.Wallet.Application.Interfaces;

using Domain.Entities;

public interface IWalletTransactionRepository
{
    Task<WalletTransaction?> GetByOperationIdAsync(Guid operationId, CancellationToken ct);
}
