using CasinoPlatform.Game.Domain.Enums;

namespace CasinoPlatform.Game.Application.Models;

public class GameResultDto
{
    public GameResult Outcome { get; set; } = default!;

    public decimal WinAmount { get; set; }

    public decimal Multiplier { get; set; }
}
