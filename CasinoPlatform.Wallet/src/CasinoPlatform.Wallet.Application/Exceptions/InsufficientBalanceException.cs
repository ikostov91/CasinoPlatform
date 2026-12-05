namespace CasinoPlatform.Wallet.Application.Exceptions;

public class InsufficientBalanceException(Guid playerId, decimal requestedAmount, decimal availableBalance)
    : Exception($"Insufficient balance for player '{playerId}'. Requested {requestedAmount}, available {availableBalance}.")
{
    public Guid PlayerId { get; } = playerId;

    public decimal RequestedAmount { get; } = requestedAmount;

    public decimal AvailableBalance { get; } = availableBalance;
}
