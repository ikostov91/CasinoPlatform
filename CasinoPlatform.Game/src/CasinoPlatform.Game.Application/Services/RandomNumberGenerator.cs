using CasinoPlatform.Game.Application.Interfaces;

namespace CasinoPlatform.Game.Application.Services;

public sealed class RandomNumberGenerator : IRandomNumberGenerator
{
    public int GenerateRandomNumber(int minInclusive, int maxExclusive)
    {
        var result = Random.Shared.Next(minInclusive, maxExclusive);
        return result;
    }
}
