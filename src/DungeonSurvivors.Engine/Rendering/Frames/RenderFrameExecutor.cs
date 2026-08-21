using System.Drawing;
using DungeonSurvivors.Engine.Rendering.Commands;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Rendering.Frames;

internal readonly struct RenderFrameExecutor
{
    private readonly IRenderer _renderer;

    internal RenderFrameExecutor(IRenderer renderer)
    {
        _renderer = renderer;
    }

    internal void Execute(RenderFrame frame, in WindowInfo outputInfo)
    {
        var outputViewport = new Viewport(
            X: 0,
            Y: 0,
            Width: outputInfo.Width,
            Height: outputInfo.Height);

        _renderer.BeginFrame();
        try
        {
            _renderer.SetViewport(outputViewport);
            _renderer.Clear(Color.Black);

            var views = frame.Views;
            for (int i = 0; i < views.Length; i++)
            {
                ExecuteView(views[i], frame.Commands);
            }

            _renderer.SetViewport(outputViewport);
            _renderer.DrawFrameRate(10, 10);
        }
        finally
        {
            _renderer.EndFrame();
        }
    }

    private void ExecuteView(RenderView view, RenderQueue commands)
    {
        _renderer.SetViewport(view.Viewport);

        _renderer.BeginCamera(view.Camera);

        commands.Execute(_renderer);

        _renderer.EndCamera();
    }
}