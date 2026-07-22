using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal sealed partial class ComponentStorage
{
    private readonly Dictionary<Type, IComponentPool> _pools = new();

    public void Add<T>(Actor actor, in T component) where T : struct
        => GetOrCreatePool<T>().Add(actor, component);

    public void Set<T>(Actor actor, in T component) where T : struct
        => GetRequiredPool<T>().Set(actor, component);

    public ref T Get<T>(Actor actor) where T : struct
        => ref GetRequiredPool<T>().Get(actor);

    public bool Has<T>(Actor actor) where T : struct
        => TryGetPool<T>(out var pool) && pool.Has(actor);

    public bool Remove<T>(Actor actor) where T : struct
        => TryGetPool<T>(out var pool) && pool.Remove(actor);

    public void RemoveAll(Actor actor)
    {
        foreach (var pool in _pools.Values)
        {
            pool.Remove(actor);
        }
    }

    internal IComponentPool FindPoolOrEmpty<T>() where T : struct
        => _pools.TryGetValue(typeof(T), out var pool)
            ? pool
            : EmptyComponentPool.Instance;

    private ComponentPool<T> GetOrCreatePool<T>() where T : struct
    {
        if (TryGetPool<T>(out var pool))
            return pool;

        pool = new ComponentPool<T>();

        _pools.Add(typeof(T), pool);

        return pool;
    }

    private ComponentPool<T> GetRequiredPool<T>()
        where T : struct
        => TryGetPool<T>(out var pool)
            ? pool
            : throw new InvalidOperationException($"No components of type {typeof(T).Name} exist.");

    private bool TryGetPool<T>(out ComponentPool<T> pool) where T : struct
    {
        if (_pools.TryGetValue(typeof(T), out var untypedPool))
        {
            pool = (ComponentPool<T>)untypedPool;
            return true;
        }

        pool = null!;
        return false;
    }
}