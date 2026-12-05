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
    [HttpPost]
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
    public async Task<IActionResult> Deposit([FromBody] DepositIntoWalletDto dto, CancellationToken ct)
    {
        var wallet = await walletService.DepositAsync(dto, ct);
        return Ok(wallet);
    }

    [HttpPost(RouteConstants.WithdrawPath)]
    public async Task<IActionResult> Withdraw([FromBody] WithdrawFromWalletDto dto, CancellationToken ct)
    {
        var wallet = await walletService.WithdrawAsync(dto, ct);
        return Ok(wallet);
    }

    [HttpPost(RouteConstants.SettleBetPath)]
    public async Task<IActionResult> SettleBet([FromBody] SettleBetDto dto, CancellationToken ct)
    {
        var wallet = await walletService.SettleBetAsync(dto, ct);
        return Ok(wallet);
    }
}
