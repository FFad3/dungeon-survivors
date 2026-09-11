using DungeonSurvivors.Engine.ECS.Collections;

namespace DungeonSurvivors.Engine.ECS.Components;

internal class ComponentStorage<T> : IComponentStorage where T : struct, IComponent
{
    private readonly DenseArray<T> _components;
    public ComponentId ComponentId { get; }
    public int Count => _components.Count;

    public ComponentStorage(ComponentId componentId, int initialCapacity = 8)
    {
        ComponentId = componentId;
        _components = new DenseArray<T>(initialCapacity);
    }

    public ref T this[int index] => ref _components[index];
    public void Erase(int index) => _components.Erase(index, out _);
    public ref T Get(int index) => ref _components[index];

    public void CopyTo(int sourceRow, IComponentStorage destination, int destinationRow)
    {
        var target = (ComponentStorage<T>)destination;
        target._components[destinationRow] = _components[sourceRow];
    }

    public void AddDefault() => _components.Add(default);

    public Span<T> AsSpan() => _components.AsSpan();
}