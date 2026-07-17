using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

public static class Engine
{
    public static EngineHost Create(
        IWindow window,
        IRenderer renderer,
        IReadOnlyList<ISystem> systems,
        IReadOnlyList<IRenderSystem> renderSystems)
    {
        var engineTime = new EngineTime();
        var world = new World();

        var allRenderSystems = new List<IRenderSystem>();
        allRenderSystems.AddRange(CreateDefaultRenderSystems());
        allRenderSystems.AddRange(renderSystems);

        var engineLoop = new EngineLoop(
            window,
            renderer,
            engineTime,
            world,
            systems,
            allRenderSystems);

        return new EngineHost(engineLoop);
    }

    private static IReadOnlyList<IRenderSystem> CreateDefaultRenderSystems()
    {
        return
        [
            new RectangleRenderSystem()
        ];
    }
}