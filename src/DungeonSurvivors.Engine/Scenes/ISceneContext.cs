using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine.Scenes;

public interface ISceneContext
{
    IWorldContext WorldContext { get; }
    //TODO: In future add something for assets
}