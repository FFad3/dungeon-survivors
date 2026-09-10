using DungeonSurvivors.Engine.ECS.Collections;
using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Archetypes;

internal class ArchetypeColumn<T> : IArchetypeColumn where T : struct, IComponent
{
    private readonly DenseArray<T> _components;
    public ComponentId ComponentId { get; }
    public int Count => _components.Count;

    public ArchetypeColumn(ComponentId componentId, int initialCapacity = 8)
    {
        ComponentId = componentId;
        _components = new DenseArray<T>(initialCapacity);
    }

    public void Erase(int index) => _components.Erase(index, out _);
    public ref T Get(int index) => ref _components[index];

    public void CopyTo(int sourceRow, IArchetypeColumn destination, int destinationRow)
    {
        var target = (ArchetypeColumn<T>)destination;
        target._components[destinationRow] = _components[sourceRow];
    }

    public void AddDefault() => _components.Add(default);
}