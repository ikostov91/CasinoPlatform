namespace CasinoPlatform.Game.Application.Models;

public class RoundResultDto
{
    public Guid RoundId { get; set; }

    public Guid OperationId { get; set; }

    public string Status { get; set; } = default!;

    public string? Outcome { get; set; } = default!;

    public decimal BetAmount { get; set; }

    public decimal WinAmount { get; set; }

    public decimal? BalanceAfter { get; set; }
}
