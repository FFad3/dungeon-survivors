using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Archetypes;

internal interface IArchetypeColumn
{
    ComponentId ComponentId { get; }
    int Count { get; }
    void Erase(int row);
    void CopyTo(int sourceRow, IArchetypeColumn destinationColumn, int destinationRow);
    void AddDefault();
}