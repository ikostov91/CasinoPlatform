namespace CasinoPlatform.Game.Infrastructure.Persistance;

using CasinoPlatform.Game.Domain.Entities;
using Microsoft.EntityFrameworkCore;

internal class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<GameRound> GameRounds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GameDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
