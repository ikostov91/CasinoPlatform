namespace CasinoPlatform.Game.Application.Exceptions;

public class GameRoundAlreadyPersistedException(Guid operationId)
    : Exception($"Operation '{operationId}' has already been processed.")
{
    public Guid OperationId { get; } = operationId;
}
