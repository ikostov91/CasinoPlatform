namespace CasinoPlatform.Wallet.Infrastructure.Persistance;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

internal sealed class WalletDbContextFactory : IDesignTimeDbContextFactory<WalletDbContext>
{
    public WalletDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__PostgresConnectionString")
                ?? "Host=localhost;Port=5432;Database=CasinoPlatform.Wallet;Username=postgres;Password=postgres;";

        var options = new DbContextOptionsBuilder<WalletDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        return new WalletDbContext(options);
    }
}
