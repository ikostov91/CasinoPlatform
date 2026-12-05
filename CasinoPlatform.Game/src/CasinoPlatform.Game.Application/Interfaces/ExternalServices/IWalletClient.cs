using CasinoPlatform.Game.Application.Models;
using CasinoPlatform.Game.Domain.Entities;

namespace CasinoPlatform.Game.Application.Interfaces.ExternalServices;

public interface IWalletClient
{
    Task<WalletSettlementResultDto?> SettleRoundAsync(GameRound round, CancellationToken ct);
}
