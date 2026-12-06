namespace CasinoPlatform.Wallet.Application.Constants;

public static class LockKeys
{
    public static string Wallet(Guid identifier) => $"wallet:{identifier}";
}
