namespace CasinoPlatform.Wallet.Application.Exceptions;

public class WalletAlreadyCreatedException(Guid playerId)
    : Exception($"Player '{playerId}' already has a wallet created.")
{
    public Guid PlayerId { get; } = playerId;
}
