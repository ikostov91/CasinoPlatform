namespace CasinoPlatform.Game.API.Controllers;

using CasinoPlatform.Game.API.Constants;
using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route(RouteConstants.GameBasePath)]
public class GameController(IGameService gameService) : ControllerBase
{
    [HttpPost(RouteConstants.BetOnGamePath)]
    public async Task<IActionResult> PlayGameRoundAsync([FromBody] PlayGameRoundDto dto, CancellationToken ct)
    {
        var roundResult = await gameService.PlayRoundAsync(dto, ct);
        return Ok(roundResult);
    }
}
