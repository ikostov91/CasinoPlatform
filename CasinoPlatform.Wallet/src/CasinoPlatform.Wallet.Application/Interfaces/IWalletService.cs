namespace CasinoPlatform.Wallet.Application.Interfaces;

using Models;

public interface IWalletService
{
    Task<WalletDto> CreateAsync(CreateWalletDto request, CancellationToken ct);

    Task<WalletDto?> GetAsync(Guid playerId, CancellationToken ct);

    Task DepositAsync(Guid playerId, decimal amount, CancellationToken ct);

    Task WithdrawAsync(Guid playerId, decimal amount, CancellationToken cancellationToken = default);

    Task SettleBetAsync(Guid playerId, decimal amount, CancellationToken cancellationToken = default);
}
