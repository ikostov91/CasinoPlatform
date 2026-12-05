namespace CasinoPlatform.Game.Application.Interfaces;

using Domain.Entities;

public interface IGameRoundRepository
{
    Task<GameRound?> GetByOperationIdAsync(Guid operationId, CancellationToken ct);

    Task AddAsync(GameRound round, CancellationToken ct);

    Task UpdateAsync(GameRound round, CancellationToken ct);
}
