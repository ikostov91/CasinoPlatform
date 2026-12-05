using CasinoPlatform.Game.Application.Models;

namespace CasinoPlatform.Game.Application.Interfaces;

public interface IGameService
{
    Task<object> PlayRoundAsync(PlayGameRoundDto dto, CancellationToken ct);
}
