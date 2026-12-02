namespace CasinoPlatform.Wallet.Infrastructure.Persistance.EntityConfigurations;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class WalletTranscationConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder
            .Property(x => x.Id)
            .IsRequired();

        builder
            .HasKey(x => x.Id);

        builder
            .HasOne(x => x.Wallet)
            .WithMany(x => x.Transactions)
            .IsRequired()
            .HasForeignKey(x => x.WalletId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .Property(x => x.OperationId)
            .IsRequired();

        builder
            .HasIndex(x => x.OperationId)
            .IsUnique();

        builder
            .Property(x => x.Type)
            .IsRequired();

        builder
            .Property(x => x.Amount)
            .IsRequired();

        builder
            .Property(x => x.BalanceBefore)
            .IsRequired();

        builder
            .Property(x => x.BalanceAfter)
            .IsRequired();
    }
}