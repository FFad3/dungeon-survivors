using Microsoft.Extensions.Logging;

namespace DungeonSurvivors.Engine.Logging;

public sealed record LoggingSettings
{
    public LogLevel MinimumLevel { get; init; } = LogLevel.Information;
    public bool UseColors { get; init; } = true;
    public bool SingleLine { get; init; } = true;
    public string TimestampFormat { get; init; } = "HH:mm:ss.fff ";
    public bool IncludeScopes { get; init; }
}