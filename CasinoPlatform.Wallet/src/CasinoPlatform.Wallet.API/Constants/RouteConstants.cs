namespace CasinoPlatform.Wallet.API.Constants;

public static class RouteConstants
{
    public const string WalletBasePath = "/api/wallet";

    public const string CreateWalletPath = $"{WalletBasePath}/{{playerId}}";

    public const string GetWalletPath = $"{WalletBasePath}/{{playerId}}";
    
    public const string DepositPath = $"{WalletBasePath}/{{playerId}}/deposit";
    
    public const string WithdrawPath = $"{WalletBasePath}/{{playerId}}/withdraw";

    public const string SettleBetPath = $"{WalletBasePath}/{{playerId}}/settle-bet";
}
