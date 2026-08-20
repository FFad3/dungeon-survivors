using DungeonSurvivors.Engine.Utils;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Storages;

/// <inheritdoc />
internal sealed class ComponentColumn<T> : IComponentColumn<T> where T : struct
{
    private readonly DenseArray<T> _components;
    public Type ComponentType => typeof(T);
    public int Count => _components.Count;

    public ComponentColumn(int initialCapacity = 16)
    {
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
}