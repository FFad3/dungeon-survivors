using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Scenes;

internal class SceneContext(IWorld world) : ISceneContext
{
    public IWorld World { get; } = world;
}