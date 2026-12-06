namespace CasinoPlatform.Wallet.Application;

using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Application.Services;
using Medallion.Threading;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<WalletService>();
        services.AddScoped<IWalletService>(serviceProvider => new LockedWalletService(
            serviceProvider.GetRequiredService<WalletService>(),
            serviceProvider.GetRequiredService<IDistributedLockProvider>()));

        return services;
    }
}
