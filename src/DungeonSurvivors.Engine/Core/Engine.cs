using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

public static class Engine
{
    public static EngineHost Create(
        IWindow window,
        IRenderer renderer,
        IReadOnlyList<ISystem> systems)
    {
        var engineTime = new EngineTime();
        var world = new World();

        var engineLoop = new EngineLoop(
            window,
            renderer,
            engineTime,
            world,
            systems);

        return new EngineHost(engineLoop);
    }
}