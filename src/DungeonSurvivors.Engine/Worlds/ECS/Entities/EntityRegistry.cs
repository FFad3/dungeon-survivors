using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

internal sealed class EntityRegistry : IEntityRegistry
{
    private readonly EntityManager _entityManager;
    private readonly ComponentManager _componentManager;

    internal EntityRegistry(
        EntityManager entityManager,
        ComponentManager componentManager)
    {
        _entityManager = entityManager;
        _componentManager = componentManager;
    }

    public int Count => _entityManager.Count;

    public Entity Create()
    {
        return _entityManager.Create();
    }

    public bool Destroy(Entity entity)
    {
        if (!_entityManager.IsAlive(entity))
            return false;

        _componentManager.RemoveAll(entity);
        _entityManager.Destroy(entity);

        return true;
    }

    public bool IsAlive(Entity entity) => _entityManager.IsAlive(entity);
}