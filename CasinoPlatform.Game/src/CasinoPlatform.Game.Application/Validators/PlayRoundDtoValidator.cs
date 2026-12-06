using CasinoPlatform.Game.Application.Models;
using FluentValidation;

namespace CasinoPlatform.Game.Application.Validators;

public sealed class PlayRoundDtoValidator : AbstractValidator<PlayRoundDto>
{
    public PlayRoundDtoValidator()
    {
        RuleFor(x => x.PlayerId)
            .NotEmpty();

        RuleFor(x => x.OperationId)
            .NotEmpty();

        RuleFor(x => x.BetAmount)
            .NotEmpty()
            .InclusiveBetween(1m, 10m);
    }
}
