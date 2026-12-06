namespace CasinoPlatform.Game.Application.Constants;

public static class LockKeys
{
    public static string GameRound(Guid operationId) => $"game:round:{operationId}";
}
