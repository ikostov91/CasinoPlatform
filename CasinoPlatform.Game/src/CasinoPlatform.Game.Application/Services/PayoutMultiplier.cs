using CasinoPlatform.Game.Application.Interfaces;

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
            return Random.Shared.Next(101, 201) / 100m;
        }

        return Random.Shared.Next(200, 1001) / 100m;
    }
}
