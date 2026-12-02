namespace CasinoPlatform.Wallet.Application.Interfaces;

using Domain.Entities;

public interface IWalletRepository
{
    Task<Wallet?> GetAsync(Guid playerId, CancellationToken ct);

    Task<Wallet> AddAsync(Wallet wallet, CancellationToken ct);

    Task UpdateAsync(Wallet wallet, CancellationToken ct);
}
