namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Initializers.Interfaces;

public interface IDataInitializer
{
    int Order { get; }

    Task InitializeAsync(string environment);
}
