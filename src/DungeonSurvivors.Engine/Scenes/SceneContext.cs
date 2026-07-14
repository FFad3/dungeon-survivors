using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Scenes;

internal class SceneContext(IViewport viewport, IWorld world) : ISceneContext
{
    public IViewport Viewport { get; } = viewport;
    public IWorld World { get; } = world;
}