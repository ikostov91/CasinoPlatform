using CasinoPlatform.Game.Application.Interfaces;
using System.Security.Cryptography;

namespace CasinoPlatform.Game.Application.Services;

public sealed class PayoutMultiplier : IPayoutMultiplier
{
    public decimal GenerateMultiplier(int probability)
    {
        if (probability <= 50)
        {
            return 0;
        }

        if (probability <= 90)
        {
            return RandomNumberGenerator.GetInt32(101, 201) / 100m;
        }

        return RandomNumberGenerator.GetInt32(200, 1001) / 100m;
    }
}
