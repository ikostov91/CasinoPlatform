using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Services;
using FluentValidation;
using Medallion.Threading;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CasinoPlatform.Game.Application;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddSingleton<IProbabilityGenerator, ProbabilityGenerator>();
        services.AddSingleton<IPayoutMultiplier, PayoutMultiplier>();
        services.AddSingleton<IGameEngine, GameEngine>();

        services.AddScoped<GameRoundService>();
        services.AddScoped<IGameRoundService>(serviceProvider => new LockedGameRoundService(
            serviceProvider.GetRequiredService<GameRoundService>(),
            serviceProvider.GetRequiredService<IDistributedLockProvider>()));

        return services;
    }
}
