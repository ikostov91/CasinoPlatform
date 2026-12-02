namespace CasinoPlatform.Wallet.Infrastructure.Persistance.EntityConfigurations;

using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder
            .Property(x => x.Id)
            .IsRequired();

        builder
            .HasKey(x => x.Id);

        builder
            .Property(x => x.PlayerId)
            .IsRequired();

        builder
            .HasIndex(x => x.PlayerId)
            .IsUnique();

        builder
            .Property(x => x.RowVersion)
            .IsRowVersion();
    }
}