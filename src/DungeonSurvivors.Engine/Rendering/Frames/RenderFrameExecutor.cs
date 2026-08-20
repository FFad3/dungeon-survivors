using System.Drawing;
using DungeonSurvivors.Engine.Rendering.Commands;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Rendering.Frames;

internal readonly struct  RenderFrameExecutor
{
    private readonly IRenderer _renderer;

    internal RenderFrameExecutor(IRenderer renderer)
    {
        _renderer = renderer;
    }

    internal void Execute(RenderFrame frame, in WindowSize outputSize)
    {
        var outputViewport = new Viewport(
            X: 0,
            Y: 0,
            Width: outputSize.Width,
            Height: outputSize.Height);

        _renderer.BeginFrame();
        try
        {
            _renderer.SetViewport(outputViewport);
            _renderer.Clear(Color.Black);

            foreach (var view in frame.Views)
            {
                ExecuteView(view, frame.Commands);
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