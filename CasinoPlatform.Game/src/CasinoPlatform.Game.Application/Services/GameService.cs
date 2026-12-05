namespace CasinoPlatform.Game.Application.Services;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Models;
using Microsoft.Extensions.Logging;

public class GameService(
    ILogger<GameService> logger) : IGameService
{
    public Task<object> PlayRoundAsync(PlayGameRoundDto dto, CancellationToken ct)
    {
        throw new NotImplementedException();
    }
}
