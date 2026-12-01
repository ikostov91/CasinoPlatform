namespace CasinoPlatform.Wallet.API.Controllers;

using CasinoPlatform.Wallet.API.Constants;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route(RouteConstants.WalletBasePath)]
public class WalletController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateWallet()
    {
        return Ok();
    }

    [HttpGet(RouteConstants.GetWalletPath)]
    public async Task<IActionResult> GetWallet()
    {
        return Ok();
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
