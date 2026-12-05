namespace CasinoPlatform.Game.Application.Interfaces;

public interface IRandomNumberGenerator
{
    int GenerateRandomNumber(int minInclusive, int maxExclusive);
}
