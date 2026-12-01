namespace CasinoPlatform.Wallet.Application.Mapping;

using Application.Models;
using CasinoPlatform.Wallet.Domain.Entities;

internal static class WalletMapper
{
    internal static WalletDto ToDto(this Wallet wallet)
    {
        return new WalletDto
        {
            PlayerId = wallet.PlayerId,
            Balance = wallet.Balance,
        };
    }
}
