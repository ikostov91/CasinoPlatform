namespace CasinoPlatform.Wallet.Application.Interfaces;

using Models;

public interface IWalletService
{
    Task<WalletDto> CreateAsync(CreateWalletDto request, CancellationToken ct);

    Task<WalletDto?> GetAsync(Guid playerId, CancellationToken ct);

    Task<WalletDto> DepositAsync(DepositIntoWalletDto dto, CancellationToken ct);

    Task<WalletDto> WithdrawAsync(WithdrawFromWalletDto dto, CancellationToken cancellationToken = default);

    Task<WalletDto> SettleBetAsync(SettleBetDto dto, CancellationToken cancellationToken = default);
}
