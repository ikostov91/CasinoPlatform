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
            .Property(x => x.RoundId)
            .IsRequired();

        builder
            .HasIndex(x => x.RoundId)
            .IsUnique();

        builder
            .Property(x => x.RoundId)
            .IsRequired();
    }
}