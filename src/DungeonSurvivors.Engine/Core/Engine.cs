using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Core;

public static class Engine
{
    public static EngineHost Create(
        IWindow window,
        IRenderer renderer,
        IInputDevice inputDevice,
        IAssetManager assets,
        Action<ISystemScheduleBuilder>? configureSystems = null,
        Action<IRenderPipelineBuilder>? configureRendering = null
    )
    {
        ArgumentNullException.ThrowIfNull(assets);
        ArgumentNullException.ThrowIfNull(configureSystems);

        var engineTime = new EngineTime();
        var world = new GameWorld();
        var input = new Input(inputDevice);

        var systemBuilder = new SystemScheduleBuilder();
        configureSystems(systemBuilder);
        var scheduler = systemBuilder.Build();

        var renderBuilder = new RenderPipelineBuilder();

        BuiltInRenderSystems.AddTo(renderBuilder);
        configureRendering?.Invoke(renderBuilder);

        var renderPipeline = new RenderPipeline(
            window,
            renderer,
            renderBuilder.Build());
        
        var engineLoop = new EngineLoop(
            window,
            input,
            engineTime,
            world,
            assets,
            scheduler,
            renderPipeline);

        return new EngineHost(engineLoop);
    }
}