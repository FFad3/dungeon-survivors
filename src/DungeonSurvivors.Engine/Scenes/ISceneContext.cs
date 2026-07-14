using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Scenes;

/// <summary>
/// Things usefull for loading/unloading scene ak assets
/// </summary>
public interface ISceneContext
{
    IViewport Viewport { get; }
    IWorld World { get; }
}