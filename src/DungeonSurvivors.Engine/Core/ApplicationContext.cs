using DungeonSurvivors.Engine.Windows;

namespace DungeonSurvivors.Engine.Core;

public sealed class ApplicationContext
{
    public required IWindowManager Window { get; init; }
}