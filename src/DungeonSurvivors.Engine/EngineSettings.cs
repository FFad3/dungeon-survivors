using DungeonSurvivors.Engine.Logging;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine;

public class EngineSettings
{
    public WindowSettings Window { get; init; } = new();

    public LoggingSettings Logging { get; init; } = new();
}