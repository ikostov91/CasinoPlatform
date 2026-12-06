using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Infrastructure.Configurations;
using CasinoPlatform.Wallet.Infrastructure.Persistance;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers.Interfaces;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;
using Medallion.Threading;
using Medallion.Threading.Postgres;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CasinoPlatform.Wallet.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionStrings = configuration.GetSection(nameof(ConnectionStrings)).Get<ConnectionStrings>();

        services
            .AddEntityFrameworkNpgsql()
            .AddDbContext<WalletDbContext>(c =>
            {
                c.UseNpgsql(connectionStrings!.PostgresConnectionString);
            });

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();

        services.AddTransient<IDataInitializer, DatabaseInitializer>();

        services.AddSingleton<IDistributedLockProvider>(
            (_) => new PostgresDistributedSynchronizationProvider(connectionStrings!.PostgresConnectionString));

        return services;
    }
}
