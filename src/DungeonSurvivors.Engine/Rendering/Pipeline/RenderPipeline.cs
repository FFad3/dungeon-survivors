using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Pipeline;

internal sealed class RenderPipeline
{
    private readonly CameraRenderSystem _cameraSystem = new();
    private readonly RectangleRenderSystem _rectangleSystem = new();
    private readonly CircleRenderSystem _circleSystem = new();
    private readonly LineRenderSystem _lineSystem = new();
    private readonly SpriteRenderSystem _spriteSystem = new();

    private readonly IWindow _window;
    private readonly RenderFrameExecutor _executor;

    internal RenderPipeline(IWindow window, IRenderer renderer)
    {
        _window = window;
        _executor = new RenderFrameExecutor(window, renderer);
    }

    internal void Render(IWorldContext world)
    {
        var frame = new RenderFrame();
        _cameraSystem.Execute(world, frame, _window.Size);

        var ctx = new RenderContext(frame);
        
        _rectangleSystem.Execute(world, ctx);
        _circleSystem.Execute(world, ctx);
        _lineSystem.Execute(world, ctx);
        _spriteSystem.Execute(world, ctx);

        frame.Prepare();
        _executor.Execute(frame);
    }
}