namespace CasinoPlatform.Game.Infrastructure;

using CasinoPlatform.Game.Application.Interfaces;
using CasinoPlatform.Game.Application.Interfaces.ExternalServices;
using CasinoPlatform.Game.Infrastructure.Configurations;
using CasinoPlatform.Game.Infrastructure.ExternalClients;
using CasinoPlatform.Game.Infrastructure.Persistance;
using CasinoPlatform.Game.Infrastructure.Persistance.Initializers;
using CasinoPlatform.Game.Infrastructure.Persistance.Initializers.Interfaces;
using CasinoPlatform.Game.Infrastructure.Persistance.Repositories;
using Medallion.Threading;
using Medallion.Threading.Postgres;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly;

public static class DependencyInjection
{
    public static IServiceCollection RegisterInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        var walletClientConfig = configuration.GetSection(nameof(WalletClientConfiguration));
        services.Configure<WalletClientConfiguration>(walletClientConfig);

        var connectionStrings = configuration.GetSection(nameof(ConnectionStrings)).Get<ConnectionStrings>();

        services.AddTransient<IDataInitializer, DatabaseInitializer>();

        services
            .AddEntityFrameworkNpgsql()
            .AddDbContext<GameDbContext>(c =>
            {
                c.UseNpgsql(connectionStrings!.PostgresConnectionString);
            });

        services.AddScoped<IGameRoundRepository, GameRoundRepository>();

        var httpResilienceConfig = configuration
            .GetSection(nameof(HttpClientResilienceConfiguration))
            .Get<HttpClientResilienceConfiguration>();

        services.AddHttpClient<IWalletClient, WalletClient>(client =>
        {
            client.BaseAddress = new Uri(walletClientConfig.Get<WalletClientConfiguration>()!.BaseAddress);
        })
        .AddResilienceHandler("wallet-client-pipeline", pipeline =>
        {
            pipeline.AddRetry(new HttpRetryStrategyOptions
            {
                MaxRetryAttempts = httpResilienceConfig!.MaxRetryAttempts,
                BackoffType = DelayBackoffType.Exponential,
                UseJitter = httpResilienceConfig!.UseJitter
            });

            pipeline.AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
            {
                FailureRatio = httpResilienceConfig.CircuitBreakerFailureRatio,
                SamplingDuration = TimeSpan.FromSeconds(httpResilienceConfig.CircuitBreakerSamplingDurationSeconds),
                MinimumThroughput = httpResilienceConfig.CircuitBreakerMinimumThroughput,
                BreakDuration = TimeSpan.FromSeconds(httpResilienceConfig.CircuitBreakerBreakDurationSeconds)
            });

            pipeline.AddTimeout(TimeSpan.FromSeconds(httpResilienceConfig.RequestTimeoutSeconds));
        });

        services.AddSingleton<IDistributedLockProvider>(
            (_) => new PostgresDistributedSynchronizationProvider(connectionStrings!.PostgresConnectionString));

        return services;
    }
}
