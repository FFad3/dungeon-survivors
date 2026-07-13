using System.Drawing;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Windows;

namespace DungeonSurvivors.Engine.Core;

public sealed class Engine
{
    private readonly IWindow _window;
    private readonly IRenderer _renderer;
    private readonly IRenderPipeline _renderPipeline;
    private readonly IEngineApplication _application;

    private bool _isRunning;
    private readonly EngineTime _time = new();
    private readonly RenderFrame _frame = new();

    public Engine(IWindow window, IRenderer renderer, IEngineApplication application, IRenderPipeline renderPipeline)
    {
        _window = window;
        _application = application;
        _renderPipeline = renderPipeline;
        _renderer = renderer;
    }

    public void Run()
    {
        if (_isRunning)
            throw new InvalidOperationException("Already game engine already running");

        _isRunning = true;

        try
        {
            Initialize();

            while (_isRunning)
            {
                if (_window.ShouldClose)
                {
                    Stop();
                    continue;
                }

                Tick();
            }
        }
        finally
        {
            Shutdown();
            _isRunning = false;
        }
    }

    private void Initialize()
    {
        _window.Create(new WindowOptions());
        _renderer.Initialize(_window);
        _time.Reset();


        var ctx = new ApplicationContext()
        {
            Window = new WindowManager(_window)
        };

        _application.Initialize(ctx);
    }

    private void Tick()
    {
        _time.Update();
        //.Update(TODO);
        RenderFrame();
    }

    private void RenderFrame()
    {
        _frame.Clear();
        _application.BuildFrame(_frame);

        Console.WriteLine(
            $"Views: {_frame.Views.Count}, " +
            $"Rectangles: {_frame.Rectangles.Count}");
        
        _renderer.BeginFrame();
        _renderer.Clear(Color.Black);

        _renderPipeline.Render(_renderer, _frame);

        _renderer.EndFrame();
    }


    public void Stop()
    {
        _isRunning = false;
    }

    private void Shutdown()
    {
        Console.WriteLine("Engine shutting down");
        _application.Shutdown();
        _renderer.Shutdown();
        _window.Destroy();
    }
}