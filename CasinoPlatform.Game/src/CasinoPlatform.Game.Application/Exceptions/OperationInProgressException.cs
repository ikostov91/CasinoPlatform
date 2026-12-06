namespace CasinoPlatform.Game.Application.Exceptions;

public class OperationInProgressException(Guid operationId)
    : Exception($"Operation '{operationId}' is already being processed.")
{
    public Guid OperationId { get; } = operationId;
}
