namespace CasinoPlatform.Game.Infrastructure.Persistance.Repositories;

using CasinoPlatform.Game.Application.Exceptions;
using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Domain.Entities;
using CasinoPlatform.Game.Infrastructure.Persistance.Extensions;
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

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.IsDuplicateOperationId())
        {
            throw new GameRoundAlreadyPersistedException(round.OperationId);
        }
    }

    public async Task UpdateAsync(GameRound round, CancellationToken ct)
    {
        dbContext.GameRounds.Update(round);

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (ex.IsDuplicateOperationId())
        {
            throw new GameRoundAlreadyPersistedException(round.OperationId);
        }
    }
}
