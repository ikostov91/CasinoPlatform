namespace CasinoPlatform.Wallet.Application.Mapping;

using Application.Models;
using CasinoPlatform.Wallet.Domain.Entities;

internal static class WalletTransactionMapper
{
    internal static WalletDto ToWalletDto(this WalletTransaction transaction)
    {
        return new WalletDto
        {
            PlayerId = transaction.Wallet.PlayerId,
            Balance = transaction.BalanceAfter,
        };
    }
}
