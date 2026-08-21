using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Utils;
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
        var context = new RenderPipelineContext(world, _window.Info);

        BuildViews(context);
        CollectRenderCommands(context);
        PrepareFrame(context);
        ExecuteFrame(context);
    }

    private void BuildViews(RenderPipelineContext context)
    {
        using (Profiler.Measure("RENDER1"))
        {
            _cameraViewCollector.Collect(context.World, context.Frame, context.OutputInfo);
        }
    }

    private void CollectRenderCommands(RenderPipelineContext context)
    {
        using (Profiler.Measure("RENDER2"))
        {
            for (int i = 0; i < _renderSystems.Length; i++)
            {
                _renderSystems[i].Execute(context.World, context.Frame.Commands);
            }
        }
    }

    private static void PrepareFrame(RenderPipelineContext context)
    {
        using (Profiler.Measure("RENDER3"))
        {
            context.Frame.Prepare();
        }
    }

    private void ExecuteFrame(RenderPipelineContext context)
    {
        using (Profiler.Measure("RENDER4"))
        {
            _executor.Execute(context.Frame, context.OutputInfo);
        }
    }

    private readonly struct RenderPipelineContext
    {
        internal RenderPipelineContext(
            World world,
            in WindowInfo outputInfo)
        {
            World = world;
            OutputInfo = outputInfo;
            Frame = new RenderFrame();
        }

        internal World World { get; }

        internal WindowInfo OutputInfo { get; }

        internal RenderFrame Frame { get; }
    }
}