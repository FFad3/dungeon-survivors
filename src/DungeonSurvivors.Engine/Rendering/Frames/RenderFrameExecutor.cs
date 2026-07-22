using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Commands;
using DungeonSurvivors.Engine.Rendering.Pipeline;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Rendering.Frames;

internal sealed class RenderFrameExecutor
{
    private readonly IWindow _window;
    private readonly IRenderer _renderer;

    internal RenderFrameExecutor(IWindow window, IRenderer renderer)
    {
        _renderer = renderer;
        _window = window;
    }

    internal void Execute(RenderFrame frame)
    {
        var windowSize = _window.Size;
        var mainViewport = new Viewport(0, 0, windowSize.Width, windowSize.Height);

        _renderer.BeginFrame();

        _renderer.SetViewport(mainViewport);

        _renderer.Clear(Color.Black);

        foreach (var view in frame.Views)
        {
            ExecuteView(view);
        }

        _renderer.SetViewport(mainViewport);
        _renderer.DrawFrameRate(10, 10);

        _renderer.EndFrame();
    }

    private void ExecuteView(RenderView view)
    {
        var description = view.Description;

        _renderer.SetViewport(description.Viewport);
        
        _renderer.DrawRectangleLines(new Rectangle2D(
            description.Viewport.X,
            description.Viewport.Y,
            description.Viewport.Width,
            description.Viewport.Height
            )
            ,1f,
            Color.Red
            );
        
        _renderer.BeginCamera(description.Camera);

        ExecuteCommands(view.Queue);

        _renderer.EndCamera();
    }

    private void ExecuteCommands(RenderQueue queue)
    {
        foreach (ref readonly var commandReference in queue.CommandRefs)
        {
            ExecuteCommand(queue, commandReference);
        }
    }

    private void ExecuteCommand(RenderQueue queue, in RenderCommandRef commandReference)
    {
        if (commandReference.Type == typeof(DrawRectangleCommand))
        {
            ref readonly var command = ref queue.Get<DrawRectangleCommand>(commandReference);
            _renderer.DrawRectangle(command.Rectangle, command.Color);
            return;
        }
        
        if (commandReference.Type == typeof(DrawCircleCommand))
        {
            ref readonly var command = ref queue.Get<DrawCircleCommand>(commandReference);
            _renderer.DrawCircle(command.Circle, command.Color);
            return;
        }
        
        if (commandReference.Type == typeof(DrawLineCommand))
        {
            ref readonly var command = ref queue.Get<DrawLineCommand>(commandReference);
            _renderer.DrawLine(command.Line,command.Thickness, command.Color);
            return;
        }

        if (commandReference.Type == typeof(DrawSpriteCommand))
        {
            ref readonly var command = ref queue.Get<DrawSpriteCommand>(commandReference);
            _renderer.DrawSprite(command.Texture, command.Source, command.Destination, command.Tint);
            return;
        }

        throw new NotSupportedException($"Unsupported render command '{commandReference.Type.Name}'.");
    }
}