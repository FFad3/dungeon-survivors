using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Times;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine;

internal sealed class EngineRuntime : IDisposable
{
    private readonly GameDefinition _gameDefinition;
    
    private readonly IWindow _window;
    private readonly IGraphicsDevice _graphics;
    private readonly IInput _input;
    private readonly ILoggerFactory _loggerFactory;
    private readonly ILogger<EngineRuntime> _logger;

    private readonly IClock _clock;
    private readonly IWorld _world;
    private readonly ISceneManager _sceneManager;
    
    private bool _isRunning;
    private bool _hasStarted;
    private bool _isDisposed;

    public EngineRuntime(
        GameDefinition gameDefinition,
        IWindow window,
        IGraphicsDevice graphics,
        IInputDevice inputDevice,
        ILoggerFactory loggerFactory)
    {
        _gameDefinition = gameDefinition ?? throw new ArgumentNullException(nameof(gameDefinition));
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _graphics = graphics ?? throw new ArgumentNullException(nameof(graphics));
        _loggerFactory = loggerFactory ?? throw new ArgumentNullException(nameof(loggerFactory));
        
        
        _logger = loggerFactory.CreateLogger<EngineRuntime>();
        _clock = new Clock();
        _world = new World();
        _input = new Input(inputDevice);
        
        _sceneManager = new SceneManager(
            _loggerFactory.CreateLogger<SceneManager>(),
            _world,
            new SceneFactory(gameDefinition.Scenes)
        );
        
        _logger.LogDebug("Engine runtime created.");
    }

    public void Run()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        if (_isRunning)
        {
            throw new InvalidOperationException(
                "Engine runtime is already running.");
        }

        if (_hasStarted)
        {
            throw new InvalidOperationException(
                "Engine runtime cannot be started more than once.");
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

    public void Stop()
    {
        _isRunning = false;
    }

    private void Initialize()
    {
        _sceneManager.LoadInitial(_gameDefinition.InitialScene);
    }
    
    private void Tick()
    {
        var inputSnapshot = _input.Capture();
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isRunning = false;
        
        _logger.LogDebug("Disposing engine runtime.");
        try
        {
            // Odwrotna kolejność zależności.
            _sceneManager.Dispose();
            _input.Dispose();
            _graphics.Dispose();
            _window.Dispose();
            
            _logger.LogDebug("Engine runtime disposed.");
        }
        finally
        {
            _isDisposed = true;
            _loggerFactory.Dispose();
        }
    }
}