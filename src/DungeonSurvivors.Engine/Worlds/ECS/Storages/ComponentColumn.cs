using DungeonSurvivors.Engine.Utils;
using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Storages;

/// <inheritdoc />
internal sealed class ComponentColumn<T> : IComponentColumn<T> where T : struct
{
    public ComponentId ComponentId { get; }
    public Type ComponentType => typeof(T);
    private readonly DenseArray<T> _components;
    public int Count => _components.Count;

    public ComponentColumn(ComponentId componentId, int initialCapacity = 16)
    {
        ComponentId = componentId;
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);
        _components = new DenseArray<T>(initialCapacity);
    }

    public void Add() => Add(default);
    public void Add(T component) => _components.Add(component);
    public void RemoveSwapBack(int index) => _components.RemoveSwapBack(index);
    public ref T Get(int index) => ref _components[index];
    public void Clear() => _components.Clear();

    public void CopyTo(int sourceIndex, IComponentColumn destination, int destinationIndex)
    {
        var dest = (IComponentColumn<T>)destination;
        dest.Get(destinationIndex) = _components[sourceIndex];
    }

    public Span<T> AsSpan() => _components.AsSpan();
}