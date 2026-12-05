using CasinoPlatform.Game.Application.Models;

namespace CasinoPlatform.Game.Application.Interfaces;

public interface IGameRoundService
{
    Task<RoundResultDto> PlayRoundAsync(PlayRoundDto dto, CancellationToken ct);
}
