using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal interface IComponentStorage
{
    int Count { get; }
    ReadOnlySpan<Actor> Entities { get; }
    bool Has(Actor actor);
    bool Remove(Actor actor);
    Actor EntityAt(int index);
}

internal class ComponentStorage<T> : IComponentStorage
    where T : struct
{
    private const int MissingDenseIndex = -1;
    private const int DefaultCapacity = 16;
    public int Count { get; private set; }
    public ReadOnlySpan<Actor> Entities => _entities.AsSpan(0, Count);

    private int[] _sparse;
    private Actor[] _entities;
    private T[] _components;

    public ComponentStorage(int initialCapacity = DefaultCapacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);

        _sparse = new int[initialCapacity];
        _entities = new Actor[initialCapacity];
        _components = new T[initialCapacity];

        Array.Fill(_sparse, MissingDenseIndex);
    }

    public void Add(Actor actor, in T component)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(actor.Id);

        EnsureSparseCapacity(actor.Id + 1);

        if (TryGetDenseIndex(actor, out _))
            throw new InvalidOperationException($"Entity {actor} already has component {typeof(T).Name}.");


        EnsureDenseCapacity(Count + 1);

        var denseIndex = Count;

        _sparse[actor.Id] = denseIndex;
        _entities[denseIndex] = actor;
        _components[denseIndex] = component;

        Count++;
    }

    public bool Has(Actor actor) => TryGetDenseIndex(actor, out _);

    public ref T Get(Actor actor)
    {
        if (!TryGetDenseIndex(actor, out var denseIndex))
            throw new InvalidOperationException($"Entity {actor} does not have component {typeof(T).Name}.");

        return ref _components[denseIndex];
    }

    public bool Remove(Actor actor)
    {
        if (!TryGetDenseIndex(actor, out var denseIndex))
            return false;

        var lastIndex = Count - 1;
        var lastEntity = _entities[lastIndex];

        if (denseIndex != lastIndex)
        {
            _components[denseIndex] = _components[lastIndex];
            _entities[denseIndex] = lastEntity;
            _sparse[lastEntity.Id] = denseIndex;
        }

        _sparse[actor.Id] = MissingDenseIndex;
        _components[lastIndex] = default;
        _entities[lastIndex] = default;

        Count--;

        return true;
    }

    private bool TryGetDenseIndex(Actor actor, out int denseIndex)
    {
        denseIndex = MissingDenseIndex;

        if (actor.Id < 0 || actor.Id >= _sparse.Length)
            return false;

        denseIndex = _sparse[actor.Id];

        if (denseIndex < 0 || denseIndex >= Count)
            return false;

        return _entities[denseIndex].Equals(actor);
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

    public Actor EntityAt(int index)
    {
        if ((uint)index >= (uint)Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index));
        }

        return _entities[index];
    }
}