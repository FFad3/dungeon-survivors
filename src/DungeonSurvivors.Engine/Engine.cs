using DungeonSurvivors.Engine.Games;
using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Logging;
using DungeonSurvivors.Engine.Windowing;
using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine;

public static class Engine
{
    public static void Run(
        IGame game,
        EngineSettings settings,
        IPlatform platform)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(platform);

        using var runtime = EngineRuntimeFactory.Create(
            game,
            settings,
            platform);

        runtime.Run();
    }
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

        ILoggerFactory? loggerFactory = null;
        IWindow? window = null;
        IGraphicsDevice? graphics = null;
        IInputDevice? inputDevice = null;

        try
        {
            loggerFactory = EngineLoggerFactory.Create(settings.Logging);
            window = platform.Windows.Create(settings.Window);
            graphics = platform.Graphics.Create(window);
            inputDevice = platform.Devices.Create();

            var gameDefinition = GameBootstrap.Build(game);

            var runtime = new EngineRuntime(
                gameDefinition,
                window,
                graphics,
                inputDevice,
                loggerFactory);

            window = null;
            graphics = null;
            inputDevice = null;
            loggerFactory = null;

            return runtime;
        }
        catch
        {
            inputDevice?.Dispose();
            graphics?.Dispose();
            window?.Dispose();
            loggerFactory?.Dispose();

            throw;
        }
    }
}