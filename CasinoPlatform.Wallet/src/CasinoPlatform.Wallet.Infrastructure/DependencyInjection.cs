namespace CasinoPlatform.Wallet.Infrastructure;

using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Infrastructure.Persistance.Repositories;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services)
    {
        services.AddScoped<IWalletRepository, WalletRepository>();

        return services;
    }
}
