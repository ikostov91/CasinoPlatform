namespace CasinoPlatform.Wallet.Application.Exceptions;

public class DuplicateOperationException(Guid operationId)
    : Exception($"Operation '{operationId}' has already been processed.")
{
    public Guid OperationId { get; } = operationId;
}
