namespace CasinoPlatform.Wallet.API.Controllers;

using CasinoPlatform.Wallet.API.Constants;
using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Application.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

[ApiController]
[Route(RouteConstants.WalletBasePath)]
public class WalletController(IWalletService walletService) : ControllerBase
{
    [HttpPost(RouteConstants.CreateWalletPath)]
    public async Task<IActionResult> CreateWallet([Required][FromBody] CreateWalletDto request, CancellationToken ct)
    {
        var wallet = await walletService.CreateAsync(request, ct);
        return Ok(wallet);
    }

    [HttpGet(RouteConstants.GetWalletPath)]
    public async Task<IActionResult> GetWallet([Required][FromRoute] Guid playerId, CancellationToken ct)
    {
        var wallet = await walletService.GetAsync(playerId, ct);
        if (wallet is null)
        {
            return NotFound();
        }
  
        return Ok(wallet);
    }

    [HttpPost(RouteConstants.DepositPath)]
    public async Task<IActionResult> Deposit()
    {
        return Ok();
    }

    [HttpPost(RouteConstants.WithdrawPath)]
    public async Task<IActionResult> Withdraw()
    {
        return Ok();
    }

    [HttpPost(RouteConstants.SettleBetPath)]
    public async Task<IActionResult> SettleBet()
    {
        return Ok();
    }
}
