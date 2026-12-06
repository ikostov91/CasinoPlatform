namespace CasinoPlatform.Game.Infrastructure.Persistance.Extensions;

using Microsoft.EntityFrameworkCore;
using Npgsql;

internal static class DbUpdateExceptionExtensions
{
    public const string GameRoundOperationIdIndex = "IX_GameRounds_OperationId";

    public static bool IsUniqueViolation(this DbUpdateException exception, string constraintName)
    {
        return exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            } postgresException
                && postgresException.ConstraintName == constraintName;
    }

    public static bool IsDuplicateOperationId(this DbUpdateException exception)
    {
        return exception.IsUniqueViolation(GameRoundOperationIdIndex);
    }
}
