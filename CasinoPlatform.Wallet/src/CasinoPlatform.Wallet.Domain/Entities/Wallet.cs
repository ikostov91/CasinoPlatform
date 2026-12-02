using System.ComponentModel.DataAnnotations;

namespace CasinoPlatform.Wallet.Domain.Entities;

public class Wallet
{
    public Guid Id { get; set; }

    public Guid PlayerId { get; set; }

    public decimal Balance { get; set; }

    public byte[] RowVersion { get; set; } = default!;

    public ICollection<WalletTransaction> Transactions { get; set; } = [];
}
