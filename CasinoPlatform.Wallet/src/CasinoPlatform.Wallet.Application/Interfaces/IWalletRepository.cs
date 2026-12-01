namespace CasinoPlatform.Wallet.Application.Interfaces;

using Domain.Entities;

public interface IWalletRepository
{
    Task<Wallet?> GetAsync(Guid playerId, CancellationToken ct);
}
