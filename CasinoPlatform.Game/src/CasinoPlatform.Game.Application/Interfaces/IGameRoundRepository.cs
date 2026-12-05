namespace CasinoPlatform.Game.Application.Interfaces;

using Domain.Entities;

public interface IGameRoundRepository
{
    Task<GameRound> AddAsync(GameRound round, CancellationToken ct);
}
