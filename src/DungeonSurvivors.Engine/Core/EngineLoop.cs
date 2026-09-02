using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Utils;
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
    /// <summary>Constant simulation step for the <see cref="UpdateStage.FixedUpdate"/> stage.</summary>
    private const float FixedTimeStep = 1f / 60f;

    /// <summary>Upper bound on fixed steps per frame, guarding against the spiral of death.</summary>
    private const int MaxFixedSteps = 5;

    private readonly IWindow _window;
    private readonly Input _input;
    private readonly IEngineTime _engineTime;
    private readonly World _world;
    private readonly IAssetManager _assets;
    private readonly ISystemScheduler _systems;

    private readonly RenderPipeline _renderPipeline;
    private float _accumulator;
    private bool _stopRequested;

    public EngineLoop(IWindow window,
        Input input,
        IEngineTime engineTime,
        World world,
        IAssetManager assets,
        ISystemScheduler systems,
        RenderPipeline renderPipeline)
    {
        _window = window;
        _input = input;
        _engineTime = engineTime;
        _systems = systems;
        _world = world;
        _assets = assets;
        _renderPipeline = renderPipeline;
    }

    public bool IsRunning { get; private set; }

    public void Run()
    {
        if (IsRunning)
            throw new InvalidOperationException("The engine loop is already running.");

        IsRunning = true;
        _stopRequested = false;

        var c = 0;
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
                c++;
                
                if (c % 100 == 0)
                {
                    Profiler.Print();
                    Profiler.Reset();
                }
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

        // One swap per frame: everything emitted during this frame becomes readable
        // in the next one. Producers never see their own writes, which is what keeps
        // event order independent of system order.
        _world.CommitEvents();

        // Rendering is driven by the pipeline, not a system stage.

        using (Profiler.Measure("Render"))
        {
            _renderPipeline.Render(_world);
        }
        //_world.AdvanceFrame();
    }

    private void RunStage(UpdateStage stage, float deltaTime)
    {
        var context = new SystemUpdateContext(
            _world,
            _assets,
            _input.Current,
            deltaTime,
            _window.Info
        );
        _systems.Get(stage).Execute(in context);

        // Structural changes recorded during the stage are applied here, between
        // stages, where nothing is iterating a query.
        _world.PlaybackCommands();
    }
}