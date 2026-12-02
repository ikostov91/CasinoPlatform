using CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers;

internal class DatabaseInitializer(WalletDbContext dbContext) : IDataInitializer
{
    public int Order => 0;

    public async Task InitializeAsync()
    {
        await dbContext.Database.MigrateAsync();
    }
}
