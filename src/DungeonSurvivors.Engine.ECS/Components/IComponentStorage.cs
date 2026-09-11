namespace DungeonSurvivors.Engine.ECS.Components;

internal interface IComponentStorage
{
    ComponentId ComponentId { get; }
    int Count { get; }
    void Erase(int row);
    void CopyTo(int sourceRow, IComponentStorage destinationColumn, int destinationRow);
    void AddDefault();
}