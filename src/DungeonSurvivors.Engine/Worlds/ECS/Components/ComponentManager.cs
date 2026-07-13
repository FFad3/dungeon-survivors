using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentManager
{
    private readonly Dictionary<Type, IComponentPool> _pools = new();
    public int ComponentCount => _pools.Values.Sum(p => p.Count);
    public int PoolsCount => _pools.Keys.Count;

    public void Add<T>(Entity entity, in T component) where T : struct
    {
        var pool = GetOrCreatePool<T>();
        pool.Add(entity, component);
    }

    public ref T Get<T>(Entity entity) where T : struct
    {
        var pool = GetPool<T>();

        if (pool is null)
            throw new InvalidOperationException($"No components of type {typeof(T).Name} exist.");

        return ref pool.Get(entity);
    }

    public bool Has<T>(Entity entity) where T : struct
    {
        var pool = GetPool<T>();

        return pool is not null && pool.Has(entity);
    }


    public void RemoveAll(Entity entity)
    {
        foreach (var pool in _pools.Values)
            pool.Remove(entity);
    }

    public bool Remove<T>(Entity entity) where T : struct
    {
        var pool = GetPool<T>();
        return pool is not null && pool.Remove(entity);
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