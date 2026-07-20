using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Logging;
using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Times;
using DungeonSurvivors.Engine.Worlds;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine;

public static class Engine
{
    public static void Run(
        IGame game,
        EngineSettings settings,
        IPlatform platform)
    {
        var gameDefinition = GameBootstrap.Build(game);

        using var loggerFactory = EngineLoggerFactory.Create(settings.Logging);
        // Platform resources.
        var window = platform.Windows.Create(settings.Window);
        using var graphics = platform.Graphics.Create(window);
        using var inputDevice = platform.Devices.Create();

        // Internal engine resources.
        var world = new World();
        var clock = new Clock();
        var input = new Input(inputDevice);

        using var scenes = new SceneManager(
            loggerFactory.CreateLogger<SceneManager>(),
            world,
            new SceneFactory(gameDefinition.Scenes));

        var runtime = new EngineRuntime(
            loggerFactory.CreateLogger<EngineRuntime>(),
            gameDefinition,
            window,
            graphics,
            input,
            clock,
            world,
            scenes
        );

        runtime.Run();
    }
}