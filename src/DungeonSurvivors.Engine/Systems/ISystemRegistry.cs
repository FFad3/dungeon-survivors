using DungeonSurvivors.Engine.Games;

namespace DungeonSurvivors.Engine.Systems;

internal interface ISystemRegistry
{
    IReadOnlyList<SystemDescriptor> Descriptors { get; }
}