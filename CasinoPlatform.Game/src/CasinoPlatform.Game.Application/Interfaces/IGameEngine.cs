using CasinoPlatform.Game.Application.Models;

namespace CasinoPlatform.Game.Application.Interfaces;

public interface IGameEngine
{
    GameResultDto Run(decimal betAmount);
}
