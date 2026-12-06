namespace CasinoPlatform.Game.Application.Interfaces;

public interface IProbabilityGenerator
{
    int GenerateRandomNumber(int minInclusive, int maxExclusive);
}
