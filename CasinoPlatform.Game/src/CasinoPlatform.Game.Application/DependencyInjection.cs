using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CasinoPlatform.Game.Application;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IGameService, GameService>();

        return services;
    }
}
