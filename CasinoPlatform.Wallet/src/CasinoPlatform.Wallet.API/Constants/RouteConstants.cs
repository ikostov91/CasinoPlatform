namespace CasinoPlatform.Wallet.API.Constants;

public static class RouteConstants
{
    public const string WalletBasePath = "/api/wallet";

    public const string GetWalletPath = $"{WalletBasePath}/{{playerId}}";
    
    public const string DepositPath = $"{WalletBasePath}/deposit";
    
    public const string WithdrawPath = $"{WalletBasePath}/withdraw";

    public const string SettleBetPath = $"{WalletBasePath}/s2s/settle-bet";
}
