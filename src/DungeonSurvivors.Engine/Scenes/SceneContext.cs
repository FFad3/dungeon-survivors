using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Scenes;

internal class SceneContext(IWorldContext worldContext) : ISceneContext
{
    public IWorldContext WorldContext { get; } = worldContext;
}