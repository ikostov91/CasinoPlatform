namespace CasinoPlatform.Game.Infrastructure.Persistance.Repositories;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Domain.Entities;

internal class GameRoundRepository(GameDbContext dbContext) : IGameRoundRepository
{
    public async Task<GameRound> AddAsync(GameRound round, CancellationToken ct)
    {
        await dbContext.Rounds.AddAsync(round, ct);
        await dbContext.SaveChangesAsync(ct);

        return round;
    }
}
