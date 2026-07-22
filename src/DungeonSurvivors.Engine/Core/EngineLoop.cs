using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Pipeline;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

/// <summary>
/// Defines the contract for the engine's main execution loop.
///
/// The engine loop is responsible for repeatedly executing engine frames
/// until a stop request is received.
/// </summary>
internal interface IEngineLoop
{
    bool IsRunning { get; }
    void Run();
    void Stop();
}

internal sealed class EngineLoop : IEngineLoop
{
    private readonly IWindow _window;
    private readonly IRenderer _renderer;
    private readonly Input _input;
    private readonly IEngineTime _engineTime;
    private readonly World _world;
    private readonly IReadOnlyList<ISystem> _systems;

    private readonly RenderPipeline _renderPipeline;
    private bool _stopRequested;

    public EngineLoop(IWindow window,
        IRenderer renderer,
        Input input,
        IEngineTime engineTime,
        World world,
        IReadOnlyList<ISystem> systems)
    {
        _window = window;
        _renderer = renderer;
        _input = input;
        _engineTime = engineTime;
        _systems = systems;
        _world = world;
        _renderPipeline = new RenderPipeline(window, renderer);
    }

    public bool IsRunning { get; private set; }

    public void Run()
    {
        if (IsRunning)
            throw new InvalidOperationException("The engine loop is already running.");

        IsRunning = true;
        _stopRequested = false;

        try
        {
            _engineTime.Start();

            while (!_stopRequested && !_window.ShouldClose)
            {
                _engineTime.BeginFrame();
                _window.ProcessEvents();

                if (_window.ShouldClose)
                    break;

                ExecuteFrame(_engineTime.DeltaTime);
            }
        }
        finally
        {
            IsRunning = false;
        }
    }

    public void Stop()
    {
        if (!IsRunning)
            return;

        _stopRequested = true;
    }

    private void ExecuteFrame(float deltaTime)
    {
        var inputSnapshot = _input.Capture();

        foreach (var system in _systems)
            system.Update(deltaTime, _world);

        // Input phase will be executed here.

        // Fixed update phase will be executed here.

        // Update phase will be executed here.

        _renderPipeline.Render(_world);
        _world.AdvanceFrame(); // This clears events probably should be in update loop
    }
}