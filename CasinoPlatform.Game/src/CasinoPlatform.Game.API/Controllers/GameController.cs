namespace CasinoPlatform.Game.API.Controllers;

using CasinoPlatform.Game.API.Constants;
using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route(RouteConstants.GameBasePath)]
public class GameController(IGameRoundService gameService) : ControllerBase
{
    [HttpPost(RouteConstants.RoundsPath)]
    public async Task<IActionResult> PlayRound([FromBody] PlayRoundDto dto, CancellationToken ct)
    {
        var roundResult = await gameService.PlayRoundAsync(dto, ct);
        return Ok(roundResult);
    }
}
