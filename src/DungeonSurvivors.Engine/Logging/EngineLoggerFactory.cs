using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

namespace DungeonSurvivors.Engine.Logging;

public class EngineLoggerFactory
{
    public static ILoggerFactory Create(LoggingSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        return LoggerFactory.Create(builder =>
        {
            builder.SetMinimumLevel(settings.MinimumLevel);

            builder.AddSimpleConsole(options =>
            {
                options.SingleLine = settings.SingleLine;
                options.TimestampFormat = settings.TimestampFormat;
                options.IncludeScopes = settings.IncludeScopes;
                options.ColorBehavior = settings.UseColors ? LoggerColorBehavior.Default : LoggerColorBehavior.Disabled;
            });
        });
    }
}