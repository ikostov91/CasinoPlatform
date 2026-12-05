namespace CasinoPlatform.Game.Infrastructure.Persistance.EntityConfigurations;

using CasinoPlatform.Game.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

internal class GameRoundConfiguration : IEntityTypeConfiguration<GameRound>
{
    public void Configure(EntityTypeBuilder<GameRound> builder)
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
            .Property(x => x.OperationId)
            .IsRequired();

        builder
            .HasIndex(x => x.OperationId)
            .IsUnique();

        builder
            .Property(x => x.WinAmount)
            .IsRequired();

        builder
            .Property(x => x.BetAmount)
            .IsRequired();

        builder.Property(x => x.RowVersion)
            .IsRowVersion();
    }
}