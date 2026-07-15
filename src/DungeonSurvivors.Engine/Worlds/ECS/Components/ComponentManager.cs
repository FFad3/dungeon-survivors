using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentManager
{
    private readonly Dictionary<Type, IComponentPool> _pools = new();
    public int ComponentCount => _pools.Values.Sum(p => p.Count);
    public int PoolsCount => _pools.Keys.Count;

    public void Add<T>(Actor actor, in T component) where T : struct
    {
        var pool = GetOrCreatePool<T>();
        pool.Add(actor, component);
    }

    public ref T Get<T>(Actor actor) where T : struct
    {
        var pool = GetPool<T>();

        if (pool is null)
            throw new InvalidOperationException($"No components of type {typeof(T).Name} exist.");

        return ref pool.Get(actor);
    }

    public bool Has<T>(Actor actor) where T : struct
    {
        var pool = GetPool<T>();

        return pool is not null && pool.Has(actor);
    }


    public void RemoveAll(Actor actor)
    {
        foreach (var pool in _pools.Values)
            pool.Remove(actor);
    }

    public bool Remove<T>(Actor actor) where T : struct
    {
        var pool = GetPool<T>();
        return pool is not null && pool.Remove(actor);
    }

    private ComponentPool<T> GetOrCreatePool<T>() where T : struct
    {
        var pool = GetPool<T>();
        if (pool != null)
            return pool;

        pool = new ComponentPool<T>();
        _pools.Add(typeof(T), pool);
        return pool;
    }

    internal ComponentPool<T>? GetPool<T>() where T : struct
    {
        if (!_pools.TryGetValue(typeof(T), out var pool))
            return null;

        return (ComponentPool<T>)pool;
    }
}