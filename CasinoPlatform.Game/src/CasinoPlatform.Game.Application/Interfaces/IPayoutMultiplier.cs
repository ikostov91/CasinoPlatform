namespace CasinoPlatform.Game.Application.Interfaces;

public interface IPayoutMultiplier
{
    decimal GenerateMultiplier(int probability);
}
