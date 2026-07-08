using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

internal class ComponentManager
{
    private readonly Dictionary<Type, IComponentStorage> _storages = new();

    public void Set<T>(Entity entity, T component) where T : struct
        => Storage<T>().Set(entity, component);

    public bool Has<T>(Entity entity) where T : struct
    {
        if (!TryStorage<T>(out var storage))
            return false;

        return storage.Has(entity);
    }

    public ref T Get<T>(Entity entity) where T : struct
    {
        if (!TryStorage<T>(out var storage))
        {
            throw new InvalidOperationException(
                $"Storage for component {typeof(T).Name} does not exist."
            );
        }

        return ref storage.Get(entity);
    }

    public void Remove<T>(Entity entity) where T : struct
    {
        if (!TryStorage<T>(out var storage))
            return;

        storage.Remove(entity);

        if (storage.Count == 0)
            _storages.Remove(storage.GetType());
    }

    /// Contiguous view over a component's dense arrays — the fast path for iterating
    /// every entity that has <typeparamref name="T"/> without per-entity lookups.
    public ComponentView<T> View<T>() where T : struct
        => TryStorage<T>(out var storage) ? storage.View() : default;

    /// A reusable handle to <typeparamref name="T"/>'s storage for cheap random access.
    public ComponentLookup<T> Lookup<T>() where T : struct
    {
        TryStorage<T>(out var storage);
        return new ComponentLookup<T>(storage);
    }

    public void RemoveAll(Entity entity)
    {
        foreach (var (_, storage) in _storages)
            storage.Remove(entity);
    }

    private IComponentStorage<T> Storage<T>() where T : struct
    {
        var type = typeof(T);

        if (_storages.TryGetValue(type, out var untypedStorage))
            return (IComponentStorage<T>)untypedStorage;

        var newStorage = new ComponentStorage<T>();
        _storages.Add(type, newStorage);
        return newStorage;
    }

    internal bool TryStorage<T>(out IComponentStorage<T> storage)
        where T : struct
    {
        var type = typeof(T);

        if (_storages.TryGetValue(type, out var untypedStorage))
        {
            storage = (IComponentStorage<T>)untypedStorage;
            return true;
        }

        storage = null!;
        return false;
    }

    public void ClearStorage<T>() where T : struct
    {
        if (!TryStorage<T>(out var storage))
            return;

        storage.Clear();
    }

    public void Clear()
    {
        foreach (var (_, storage) in _storages)
            storage.Clear();
    }
}