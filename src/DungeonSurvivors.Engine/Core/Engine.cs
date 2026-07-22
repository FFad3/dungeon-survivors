using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

public static class Engine
{
    public static EngineHost Create(
        IWindow window,
        IRenderer renderer,
        IInputDevice inputDevice,
        IAssetManager assets,
        Action<ISystemScheduleBuilder> configureSystems)
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(configureSystems);

        var engineTime = new EngineTime();
        var world = new World();
        var input = new Input(inputDevice);

        var systemBuilder = new SystemScheduleBuilder();
        configureSystems(systemBuilder);
        var scheduler = systemBuilder.Build();

        var engineLoop = new EngineLoop(
            window,
            renderer,
            input,
            engineTime,
            world,
            assets,
            scheduler);

        return new EngineHost(engineLoop);
    }
}
