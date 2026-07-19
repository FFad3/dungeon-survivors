using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Times;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine;

internal sealed class EngineRuntime
{
    private readonly ILogger<EngineRuntime> _logger;
    private readonly GameDefinition _gameDefinition;

    private readonly IWindow _window;
    private readonly IGraphicsDevice _graphics;
    //private readonly IInput _input;

    private readonly Clock _clock;
    private readonly World _world;
    private readonly SceneManager _sceneManager;

    private bool _isRunning;
    private bool _hasStarted;

    public EngineRuntime(
        ILogger<EngineRuntime> logger,
        GameDefinition gameDefinition,
        IWindow window,
        IGraphicsDevice graphics,
        //IInput input,
        Clock clock,
        World world,
        SceneManager sceneManager
    )
    {
        _logger = logger;
        _gameDefinition = gameDefinition;
        _window = window;
        _graphics = graphics;
        //_input = input;
        _clock = clock;
        _world = world;
        _sceneManager = sceneManager;
        _logger.LogDebug("Engine runtime created.");
    }

    public void Run()
    {
        if (_isRunning)
        {
            throw new InvalidOperationException("Engine runtime is already running.");
        }

        if (_hasStarted)
        {
            throw new InvalidOperationException("Engine runtime cannot be started more than once.");
        }

        _hasStarted = true;
        _isRunning = true;

        try
        {
            Initialize();
            _clock.Reset();
            while (_isRunning && !_window.ShouldClose)
            {
                _clock.Update();
                _window.ProcessEvents();

                if (_window.ShouldClose)
                {
                    break;
                }

                _sceneManager.ApplyPendingChange();

                Tick();
            }
        }
        finally
        {
            _isRunning = false;
        }
    }

    private void Initialize()
    {
        _sceneManager.LoadInitial(_gameDefinition.InitialScene);
    }

    private void Tick()
    {
        //var inputSnapshot = _input.Capture();
    }
}