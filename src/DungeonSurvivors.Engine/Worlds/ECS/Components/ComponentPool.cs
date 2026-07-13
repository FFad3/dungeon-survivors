using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentPool<T> : IComponentPool
    where T : struct
{
    private const int MissingDenseIndex = -1;
    private const int DefaultCapacity = 16;
    public int Count { get; private set; }
    public ReadOnlySpan<Entity> Entities => _entities.AsSpan(0, Count);

    private int[] _sparse;
    private Entity[] _entities;
    private T[] _components;

    public ComponentPool(int initialCapacity = DefaultCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);

        _sparse = new int[initialCapacity];
        _entities = new Entity[initialCapacity];
        _components = new T[initialCapacity];

        Array.Fill(_sparse, MissingDenseIndex);
    }

    public void Add(Entity entity, in T component)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(entity.Id);

        EnsureSparseCapacity(entity.Id + 1);

        if (TryGetDenseIndex(entity, out _))
            throw new InvalidOperationException($"Entity {entity} already has component {typeof(T).Name}.");


        EnsureDenseCapacity(Count + 1);

        var denseIndex = Count;

        _sparse[entity.Id] = denseIndex;
        _entities[denseIndex] = entity;
        _components[denseIndex] = component;

        Count++;
    }

    public bool Has(Entity entity) => TryGetDenseIndex(entity, out _);

    public ref T Get(Entity entity)
    {
        if (!TryGetDenseIndex(entity, out var denseIndex))
            throw new InvalidOperationException($"Entity {entity} does not have component {typeof(T).Name}.");

        return ref _components[denseIndex];
    }

    public bool Remove(Entity entity)
    {
        if (!TryGetDenseIndex(entity, out var denseIndex))
            return false;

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

        return true;
    }

    private bool TryGetDenseIndex(Entity entity, out int denseIndex)
    {
        denseIndex = MissingDenseIndex;

        if (entity.Id < 0 || entity.Id >= _sparse.Length)
            return false;

        denseIndex = _sparse[entity.Id];

        if (denseIndex < 0 || denseIndex >= Count)
            return false;

        return _entities[denseIndex].Equals(entity);
    }

    private void EnsureSparseCapacity(int desiredLength)
    {
        if (_sparse.Length >= desiredLength)
            return;

        var oldLength = _sparse.Length;
        var newLength = oldLength;

        while (newLength < desiredLength)
            newLength *= 2;


        Array.Resize(ref _sparse, newLength);
        Array.Fill(_sparse, MissingDenseIndex, oldLength, newLength - oldLength);
    }

    private void EnsureDenseCapacity(int desiredLength)
    {
        if (_components.Length >= desiredLength)
        {
            return;
        }

        var newLength = _components.Length;

        while (newLength < desiredLength)
            newLength *= 2;

        Array.Resize(ref _components, newLength);
        Array.Resize(ref _entities, newLength);
    }

    public Entity EntityAt(int index)
    {
        if ((uint)index >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index));
        }

        return _entities[index];
    }
}