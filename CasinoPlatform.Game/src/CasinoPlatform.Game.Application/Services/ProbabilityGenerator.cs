using CasinoPlatform.Game.Application.Interfaces;
using System.Security.Cryptography;
namespace CasinoPlatform.Game.Application.Services;

public sealed class ProbabilityGenerator : IProbabilityGenerator
{
    public int GenerateRandomNumber(int minInclusive, int maxExclusive)
    {
        var result = RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);
        return result;
    }
}
