namespace CasinoPlatform.Wallet.Application;

using CasinoPlatform.Wallet.Application.Interfaces;
using CasinoPlatform.Wallet.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IWalletService, WalletService>();

        return services;
    }
}
