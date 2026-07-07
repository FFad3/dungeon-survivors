using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

internal sealed class ComponentStorage<T> : IComponentStorage<T>
    where T : struct
{
    private const int MissingDenseIndex = -1;
    private int[] _sparse;
    private Entity[] _entities;
    private T[] _components;

    public ComponentStorage(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);
        _sparse = new int[initialCapacity];
        Array.Fill(_sparse, MissingDenseIndex);
        _entities = new Entity[initialCapacity];
        _components = new T[initialCapacity];
        Count = 0;
        ComponentType = typeof(T);
    }

    public Type ComponentType { get; }
    public int Count { get; private set; }

    public bool Has(Entity entity) => TryGetDenseIndex(entity, out _);

    public void Remove(Entity entity)
    {
        if (!TryGetDenseIndex(entity, out var denseIndex))
            return;

        var lastIndex = Count - 1;
        var lastEntity = _entities[lastIndex];

        if (denseIndex != lastIndex)
        {
            _components[denseIndex] = _components[lastIndex];
            _entities[denseIndex] = lastEntity;
            _sparse[lastEntity.Id] = denseIndex;
        }

        _sparse[entity.Id] = MissingDenseIndex;
        _components[lastIndex] = default;
        _entities[lastIndex] = default;

        Count--;
    }

    public void Clear()
    {
        Array.Clear(_components, 0, Count);
        Array.Clear(_entities, 0, Count);
        Array.Fill(_sparse, MissingDenseIndex);
        Count = 0;
    }

    public ref Entity EntityAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        return ref _entities[index];
    }

    public ref T ComponentAt(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Count);
        return ref _components[index];
    }

    public void Set(Entity entity, T component)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(entity.Id);
        var desiredLenght = entity.Id + 1;
        EnsureSparseCapacity(desiredLenght);

        if (TryGetDenseIndex(entity, out var denseIndex))
        {
            _components[denseIndex] = component;
            return;
        }

        Add(entity, component);
    }

    private void Add(Entity entity, T component)
    {
        EnsureDenseCapacity(Count + 1);
        var index = Count;
        _sparse[entity.Id] = index;
        _components[index] = component;
        _entities[index] = entity;
        Count++;
    }

    public ref T Get(Entity entity)
    {
        if (!TryGetDenseIndex(entity, out var denseIndex))
            throw new InvalidOperationException($"Entity {entity} does not have component {typeof(T).Name}.");

        return ref _components[denseIndex];
    }

    public ComponentView<T> View()
        => new(
            _entities.AsSpan(0, Count),
            _components.AsSpan(0, Count)
        );


    private bool TryGetDenseIndex(Entity entity, out int denseIndex)
    {
        denseIndex = MissingDenseIndex;

        if (entity.Id < 0 || entity.Id >= _sparse.Length)
            return false;

        denseIndex = _sparse[entity.Id];

        if (denseIndex < 0 || denseIndex >= Count)
            return false;

        if (!_entities[denseIndex].Equals(entity))
            return false;

        return true;
    }

    private void EnsureSparseCapacity(int desiredLenght)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(desiredLenght);

        if (_sparse.Length >= desiredLenght)
            return;

        var oldLenght = _sparse.Length;
        var newLenght = oldLenght;

        while (newLenght < desiredLenght)
            newLenght *= 2;

        Array.Resize(ref _sparse, newLenght);
        Array.Fill(_sparse, MissingDenseIndex, oldLenght, newLenght - oldLenght);
    }

    private void EnsureDenseCapacity(int desiredLenght)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(desiredLenght);

        if (_components.Length >= desiredLenght)
            return;

        var oldLenght = _components.Length;
        var newLenght = oldLenght;

        while (newLenght < desiredLenght)
            newLenght *= 2;

        Array.Resize(ref _components, newLenght);
        Array.Fill(_components, default, oldLenght, newLenght - oldLenght);
        Array.Resize(ref _entities, newLenght);
        Array.Fill(_entities, default, oldLenght, newLenght - oldLenght);
    }
}