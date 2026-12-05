namespace CasinoPlatform.Wallet.Infrastructure.Persistance.Extensions;

using Microsoft.EntityFrameworkCore;
using Npgsql;

internal static class DbUpdateExceptionExtensions
{
    public const string WalletPlayerIdIndex = "IX_Wallets_PlayerId";
    public const string WalletOperationIdIndex = "IX_WalletTransactions_OperationId";

    public static bool IsUniqueViolation(this DbUpdateException exception)
    {
        return exception.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation
        };
    }

    public static bool IsUniqueViolation(this DbUpdateException exception, string constraintName)
    {
        return exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            } postgresException
                && postgresException.ConstraintName == constraintName;
    }

    public static bool IsDuplicatePlayerId(this DbUpdateException exception)
    {
        return exception.IsUniqueViolation(WalletPlayerIdIndex);
    }

    public static bool IsDuplicateOperationId(this DbUpdateException exception)
    {
        return exception.IsUniqueViolation(WalletOperationIdIndex);
    }
}
