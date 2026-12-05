namespace CasinoPlatform.Wallet.Application.Exceptions;

public class WalletNotFoundException(Guid playerId)
    : Exception($"Wallet not found for player '{playerId}'.")
{
    public Guid PlayerId { get; } = playerId;
}
