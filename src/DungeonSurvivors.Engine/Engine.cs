using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Times;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine;
//TODO: Add some kind of logger
//TODO: Input uses InputtDevice to capture snapshot
public static class Engine
{
    public static void Run(IGame game, EngineSettings settings, IPlatform platform)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(platform);

        using var window = platform.Windows.Create(settings.Window);
        using var graphics = platform.Graphics.Create(window);
        var inputDevice = platform.Devices.Create();

        var builder = new GameBuilder();
        game.Configure(builder);
        var systems = builder.Build();
        var pipeline = new GameSystemPipeline(systems);

        var world = new World();
        var sceneContext = new SceneContext(window, world);
        using var scenes = new SceneManager(sceneContext);

        scenes.LoadInitial(game.CreateInitialScene());

        var clock = new Clock();
        var runtime = new EngineRuntime(
            clock,
            world,
            window,
            scenes,
            pipeline);

        try
        {
            runtime.Run();
        }
        finally
        {
            window.Dispose();
        }
    }
}

public class EngineSettings
{
    public WindowSettings Window { get; set; }
}

internal static class EngineRuntimeFactory
{
    public static EngineRuntime Create(
        IGame game,
        EngineSettings settings,
        IPlatform platform)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(platform);

        var builder = new GameBuilder();

        game.Configure(builder);

        var pipeline = new GameSystemPipeline(
            builder.Build());

        var initialScene = game.CreateInitialScene()
                           ?? throw new InvalidOperationException(
                               "The game returned a null initial scene.");

        IWindow? window = null;
        IGraphicsDevice? graphics = null;
        IInput? input = null;
        IWorld? world = null;
        ISceneManager? scenes = null;

        try
        {
            window = platform.Windows.Create(
                settings.Window);

            graphics = platform.Graphics.Create(
                window);

            var inputDevice = platform.Devices.Create();

            // Input przejmuje własność IInputDevice.
            input = new Input(inputDevice);

            world = new World();

            var clock = new Clock();

            var sceneContext = new SceneContext(
                window,
                world);

            scenes = new SceneManager(sceneContext);
            scenes.LoadInitial(initialScene);

            return new EngineRuntime(
                clock,
                world,
                window,
                graphics,
                input,
                scenes,
                pipeline);
        }
        catch
        {
            // Jeżeli konstrukcja nie zakończyła się sukcesem,
            // factory sprząta częściowo utworzony graf.
            scenes?.Dispose();
            world?.Dispose();
            input?.Dispose();
            graphics?.Dispose();
            window?.Dispose();

            throw;
        }
    }
}
//TODO: determin ownership and disposal of objects
internal sealed class EngineRuntime : IDisposable
{
    private readonly IClock _clock;
    private readonly IWorld _world;
    private readonly IWindow _window;
    private readonly IGraphicsDevice _graphics;
    private readonly IInput _input;
    private readonly ISceneManager _sceneManager;
    private readonly IGameSystemPipeline _systems;

    private bool _isRunning;
    private bool _hasStarted;
    private bool _isDisposed;

    public EngineRuntime(
        IClock clock,
        IWorld world,
        IWindow window,
        IGraphicsDevice graphics,
        IInput input,
        ISceneManager sceneManager,
        IGameSystemPipeline systems)
    {
        _clock = clock
            ?? throw new ArgumentNullException(nameof(clock));

        _world = world
            ?? throw new ArgumentNullException(nameof(world));

        _window = window
            ?? throw new ArgumentNullException(nameof(window));

        _graphics = graphics
            ?? throw new ArgumentNullException(nameof(graphics));

        _input = input
            ?? throw new ArgumentNullException(nameof(input));

        _sceneManager = sceneManager
            ?? throw new ArgumentNullException(nameof(sceneManager));

        _systems = systems
            ?? throw new ArgumentNullException(nameof(systems));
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

    private void Tick()
    {
        var inputSnapshot = _input.Capture();

        // Na razie możesz jeszcze używać starej sygnatury.
        _systems.Update( _world, _clock.DeltaTime);

        // Później:
        // var frame = new FrameContext(
        //     _clock.DeltaTime,
        //     inputSnapshot);
        //
        // _systems.Update(_world, in frame);
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _isRunning = false;

        try
        {
            // Odwrotna kolejność zależności.
            _sceneManager.Dispose();
            _input.Dispose();
            _graphics.Dispose();
            _window.Dispose();
        }
        finally
        {
            _isDisposed = true;
        }
    }
}