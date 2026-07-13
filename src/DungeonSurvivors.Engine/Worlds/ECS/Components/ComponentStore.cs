using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal class ComponentStore : IComponentStore
{
    private readonly EntityManager _entityManager;
    private readonly ComponentManager _componentManager;

    public ComponentStore(EntityManager entityManager, ComponentManager componentManager)
    {
        _entityManager = entityManager;
        _componentManager = componentManager;
    }

    public int ComponentCount => _componentManager.ComponentCount;
    public int PoolCount => _componentManager.PoolsCount;

    public void Add<T>(Entity entity, in T component) where T : struct
    {
        EnsureAlive(entity);
        _componentManager.Add(entity, component);
    }

    public bool Has<T>(Entity entity) where T : struct
    {
        if (!_entityManager.IsAlive(entity))
            return false;

        return _componentManager.Has<T>(entity);
    }

    public ref T Get<T>(Entity entity) where T : struct
    {
        EnsureAlive(entity);

        return ref _componentManager.Get<T>(entity);
    }

    public bool Remove<T>(Entity entity) where T : struct
    {
        if (!_entityManager.IsAlive(entity))
            return false;

        return _componentManager.Remove<T>(entity);
    }

    private void EnsureAlive(Entity entity)
    {
        if (!_entityManager.IsAlive(entity))
        {
            throw new InvalidOperationException($"Entity {entity} is not alive.");
        }
    }
}