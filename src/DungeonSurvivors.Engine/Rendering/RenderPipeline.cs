using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering;

internal sealed class RenderPipeline
{
    private readonly IRenderSystem[] _renderSystems;
    private readonly CameraViewCollector _cameraViewCollector = new();

    private readonly IWindow _window;
    private readonly RenderFrameExecutor _executor;

    internal RenderPipeline(IWindow window, IRenderer renderer, IEnumerable<IRenderSystem> systems)
    {
        _window = window;
        _executor = new RenderFrameExecutor(renderer);
        _renderSystems = systems.ToArray();
    }

    internal void Render(World world)
    {
        var context = new RenderPipelineContext(world, _window.Size);

        BuildViews(context);
        CollectRenderCommands(context);
        PrepareFrame(context);
        ExecuteFrame(context);
    }

    private void BuildViews(RenderPipelineContext context)
    {
        _cameraViewCollector.Collect(context.World, context.Frame, context.OutputSize);
    }

    private void CollectRenderCommands(RenderPipelineContext context)
    {
        foreach (var renderSystem in _renderSystems)
        {
            renderSystem.Execute(context.World, context.Frame.Commands);
        }
    }
    
    private static void PrepareFrame(RenderPipelineContext context)
    {
        context.Frame.Prepare();
    }

    private void ExecuteFrame(RenderPipelineContext context)
    {
        _executor.Execute(context.Frame, context.OutputSize);
    }

    private readonly struct RenderPipelineContext
    {
        internal RenderPipelineContext(
            World world,
            in WindowSize outputSize)
        {
            World = world;
            OutputSize = outputSize;
            Frame = new RenderFrame();
        }

        internal World World { get; }

        internal WindowSize OutputSize { get; }

        internal RenderFrame Frame { get; }
    }
}