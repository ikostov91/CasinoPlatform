namespace CasinoPlatform.Game.Infrastructure.Persistance.Repositories;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Domain.Entities;
using Microsoft.EntityFrameworkCore;

internal class GameRoundRepository(GameDbContext dbContext) : IGameRoundRepository
{
    public Task<GameRound?> GetByOperationIdAsync(Guid operationId, CancellationToken ct)
    {
        return dbContext.GameRounds
            .SingleOrDefaultAsync(x => x.OperationId == operationId, ct);
    }

    public async Task AddAsync(GameRound round, CancellationToken ct)
    {
        await dbContext.GameRounds.AddAsync(round, ct);
        await dbContext.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(GameRound round, CancellationToken ct)
    {
        dbContext.GameRounds.Update(round);
        await dbContext.SaveChangesAsync(ct);
    }
}
