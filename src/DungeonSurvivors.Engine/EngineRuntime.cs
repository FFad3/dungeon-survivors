using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Times;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine;

internal sealed class EngineRuntime
{
    /// <summary>Constant simulation step for the <see cref="UpdateStage.FixedUpdate"/> stage.</summary>
    private const float FixedTimeStep = 1f / 60f;

    /// <summary>Upper bound on fixed steps per frame, guarding against the spiral of death.</summary>
    private const int MaxFixedSteps = 5;

    private readonly ILogger<EngineRuntime> _logger;
    private readonly GameDefinition _gameDefinition;

    private readonly IWindow _window;
    private readonly IGraphicsDevice _graphics;
    private readonly Input _input;

    private readonly Clock _clock;
    private readonly World _world;
    private readonly SceneManager _sceneManager;
    private readonly ISystemScheduler _systems;

    private float _accumulator;

    private bool _isRunning;
    private bool _hasStarted;

    public EngineRuntime(
        ILogger<EngineRuntime> logger,
        GameDefinition gameDefinition,
        IWindow window,
        IGraphicsDevice graphics,
        Input input,
        Clock clock,
        World world,
        SceneManager sceneManager
    )
    {
        _logger = logger;
        _gameDefinition = gameDefinition;
        _window = window;
        _graphics = graphics;
        _input = input;
        _clock = clock;
        _world = world;
        _sceneManager = sceneManager;
        _systems = gameDefinition.Systems;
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

                Tick(_clock.DeltaTime);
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

    private void Tick(float deltaTime)
    {
        // Advance the input frame state exactly once; stages then read the
        // current snapshot through _input.Current.
        _input.Capture();

        // Input — variable cadence, once per frame.
        RunStage(UpdateStage.Input, deltaTime);

        // FixedUpdate — fixed cadence. The accumulator advances the simulation
        // in constant steps regardless of frame rate, so physics stays
        // deterministic. MaxFixedSteps caps catch-up to avoid the spiral of death.
        _accumulator += deltaTime;

        var steps = 0;
        while (_accumulator >= FixedTimeStep && steps < MaxFixedSteps)
        {
            RunStage(UpdateStage.FixedUpdate, FixedTimeStep);
            _accumulator -= FixedTimeStep;
            steps++;
        }

        // Update / LateUpdate — variable cadence, once per frame.
        RunStage(UpdateStage.Update, deltaTime);
        RunStage(UpdateStage.LateUpdate, deltaTime);

        // Render — variable cadence, once per frame.
        RunStage(UpdateStage.Render, deltaTime);

        _world.EndFrame();
    }

    private void RunStage(UpdateStage stage, float deltaTime)
    {
        var context = new SystemUpdateContext(_world, _input.Current, deltaTime);
        _systems.Get(stage).Execute(in context);
    }
}
