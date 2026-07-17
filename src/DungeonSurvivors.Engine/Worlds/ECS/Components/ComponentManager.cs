using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentManager
{
    private readonly Dictionary<Type, IComponentStorage> _pools = new();
    public int ComponentCount => _pools.Values.Sum(p => p.Count);
    public int PoolsCount => _pools.Keys.Count;

    public void Add<T>(Actor actor, in T component) where T : struct
    {
        var pool = GetOrCreateStorage<T>();
        pool.Add(actor, component);
    }

    public ref T Get<T>(Actor actor) where T : struct
    {
        var pool = GetStorage<T>();

        if (pool is null)
            throw new InvalidOperationException($"No components of type {typeof(T).Name} exist.");

        return ref pool.Get(actor);
    }

    public bool Has<T>(Actor actor) where T : struct
    {
        var pool = GetStorage<T>();

        return pool is not null && pool.Has(actor);
    }


    public void RemoveAll(Actor actor)
    {
        foreach (var pool in _pools.Values)
            pool.Remove(actor);
    }

    public bool Remove<T>(Actor actor) where T : struct
    {
        var pool = GetStorage<T>();
        return pool is not null && pool.Remove(actor);
    }

    private ComponentStorage<T> GetOrCreateStorage<T>() where T : struct
    {
        var pool = GetStorage<T>();
        if (pool != null)
            return pool;

        pool = new ComponentStorage<T>();
        _pools.Add(typeof(T), pool);
        return pool;
    }

    internal ComponentStorage<T>? GetStorage<T>() where T : struct
    {
        if (!_pools.TryGetValue(typeof(T), out var pool))
            return null;

        return (ComponentStorage<T>)pool;
    }
}