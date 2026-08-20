using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Pipeline;

internal sealed class RenderPipeline
{
    private readonly IRenderSystem[] _systems;
    private readonly CameraRenderSystem _cameraSystem = new();

    private readonly IWindow _window;
    private readonly RenderFrameExecutor _executor;

    internal RenderPipeline(IWindow window, IRenderer renderer, IEnumerable<IRenderSystem> systems)
    {
        _window = window;
        _executor = new RenderFrameExecutor(window, renderer);
        _systems = systems.ToArray();
    }

    internal void Render(World world)
    {
        var context = new RenderPipelineContext(world, _window.Size);

        BuildViews(context);
        CollectRenderCommands(context);
        PrepareFrame(context);
        ExecuteFrame(context);

        var frame = new RenderFrame();
        _cameraSystem.Execute(world, frame, _window.Size);

        var ctx = new RenderContext(frame);

        for (int i = 0; i < _systems.Length; i++)
            _systems[i].Execute(world, ctx);

        frame.Prepare();
        _executor.Execute(frame);
    }

    private void BuildViews(RenderPipelineContext context)
    {
        throw new NotImplementedException();
    }

    private void ExecuteFrame(RenderPipelineContext context)
    {
        throw new NotImplementedException();
    }

    private void PrepareFrame(RenderPipelineContext context)
    {
        throw new NotImplementedException();
    }

    private void CollectRenderCommands(RenderPipelineContext context)
    {
        throw new NotImplementedException();
    }
}

internal sealed class RenderPipelineContext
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