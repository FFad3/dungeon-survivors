using DungeonSurvivors.Engine.Utils;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Storages;

/// <inheritdoc />
internal sealed class ComponentStorage<T> : IComponentStorage<T> where T : struct
{
    public Type ComponentType => typeof(T);

    private readonly DenseArray<T> _components;
    public int Count => _components.Count;

    public ComponentStorage(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);
        _components = new DenseArray<T>(initialCapacity);
    }

    public void AddDefault() => Add(default);
    public void Add(T component) => _components.Add(component);

    public void RemoveSwapBack(int index) => _components.RemoveSwapBack(index);
    public ref T Get(int index) => ref _components[index];

    public void Clear() => _components.Clear();
}