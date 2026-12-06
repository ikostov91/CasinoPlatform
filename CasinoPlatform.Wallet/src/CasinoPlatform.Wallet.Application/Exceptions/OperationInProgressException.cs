namespace CasinoPlatform.Wallet.Application.Exceptions;

public class OperationInProgressException(Guid identifier)
    : Exception($"Operation '{identifier}' is already being processed.")
{
    public Guid Identifier { get; } = identifier;
}
