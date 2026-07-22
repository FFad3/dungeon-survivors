using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal interface IComponentPool
{
    int Count { get; }
    ReadOnlySpan<Actor> Actors { get; }
    bool Has(Actor actor);
    bool Remove(Actor actor);
}

internal class ComponentPool<T> : IComponentPool
    where T : struct
{
    private readonly SparseSet<Actor> _actors;

    private T[] _components;

    public ComponentPool(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);

        _actors = new SparseSet<Actor>((actor) => actor.Id, initialCapacity);
        _components = new T[initialCapacity];
    }

    public int Count => _actors.Count;
    public ReadOnlySpan<Actor> Actors => _actors.Values;

    public void Add(Actor actor, in T component)
    {
        EnsureCapacity(_actors.Count + 1);
        var denseIndex = _actors.Add(actor);
        _components[denseIndex] = component;
    }

    public void Set(Actor actor, in T component)
    {
        var denseIndex = GetDenseIndex(actor);
        _components[denseIndex] = component;
    }

    public bool Has(Actor actor) => _actors.Contains(actor);

    public ref T Get(Actor actor)
    {
        if (!_actors.TryGetDenseIndex(actor, out var denseIndex))
            throw new InvalidOperationException($"Actor {actor.Id} does not have component {typeof(T).Name}.");

        return ref _components[denseIndex];
    }

    public bool Remove(Actor actor)
    {
        if (!_actors.TryGetDenseIndex(actor, out var denseIndex))
            return false;

        var lastIndex = Count - 1;
        if (denseIndex != lastIndex)
        {
            _components[denseIndex] = _components[lastIndex];
        }

        _components[lastIndex] = default;

        _actors.Remove(actor);

        return true;
    }

    private int GetDenseIndex(Actor actor)
    {
        if (!_actors.TryGetDenseIndex(actor, out var denseIndex))
            throw new InvalidOperationException($"Actor {actor} does not have component {typeof(T).Name}.");

        return denseIndex;
    }

    private void EnsureCapacity(int requiredLength)
    {
        if (_components.Length >= requiredLength)
            return;

        var oldLength = _components.Length;
        var newLength = oldLength;

        while (newLength < requiredLength)
            newLength *= 2;

        Array.Resize(ref _components, newLength);
    }
}