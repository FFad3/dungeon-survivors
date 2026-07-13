using DungeonSurvivors.Engine.Input;
using DungeonSurvivors.Engine.Windows;

namespace DungeonSurvivors.Engine.Core;

public sealed class ApplicationContext
{
    public required IWindowManager Window { get; init; }
    public required IInput Input { get; init; }
}
