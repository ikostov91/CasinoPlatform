namespace CasinoPlatform.Game.Infrastructure;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Infrastructure.Configurations;
using CasinoPlatform.Game.Infrastructure.Persistance;
using CasinoPlatform.Game.Infrastructure.Persistance.Initializers;
using CasinoPlatform.Game.Infrastructure.Persistance.Initializers.Interfaces;
using CasinoPlatform.Game.Infrastructure.Persistance.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionStrings = configuration.GetSection(nameof(ConnectionStrings)).Get<ConnectionStrings>();

        services
            .AddEntityFrameworkNpgsql()
            .AddDbContext<GameDbContext>(c =>
            {
                c.UseNpgsql(connectionStrings!.PostgresConnectionString);
            });

        services.AddScoped<IGameRoundRepository, GameRoundRepository>();

        services.AddTransient<IDataInitializer, DatabaseInitializer>();

        return services;
    }
}
