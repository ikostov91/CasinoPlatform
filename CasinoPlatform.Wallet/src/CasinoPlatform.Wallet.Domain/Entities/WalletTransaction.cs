using CasinoPlatform.Wallet.Domain.Enums;

namespace CasinoPlatform.Wallet.Domain.Entities;

public class WalletTransaction
{
    public int Id { get; set; }

    public Guid WalletId { get; set;}

    public Wallet Wallet { get; set; } = default!;

    public Guid OperationId { get; set; }

    public TransactionType Type { get; set; }

    public decimal Amount { get; set; }

    public decimal BalanceBefore { get; set; }

    public decimal BalanceAfter { get; set; }
}
