namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers;

using Interfaces;
using Microsoft.EntityFrameworkCore;

internal class DatabaseInitializer(WalletDbContext dbContext) : IDataInitializer
{
    public int Order => 0;

    public async Task InitializeAsync(string environment)
    {
        if (environment.Equals("Development", StringComparison.OrdinalIgnoreCase))
        {
            await dbContext.Database.MigrateAsync();
        }
    }
}
