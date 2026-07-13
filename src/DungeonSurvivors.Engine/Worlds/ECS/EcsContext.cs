using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public class EcsContext : IEcsContext
{
    public IEntityRegistry Entities { get; }
    public IComponentStore Components { get; }
    public IQueryService Queries { get; }

    internal EcsContext()
    {
        var entityManager = new EntityManager();
        var componentManager = new ComponentManager();

        Entities = new EntityRegistry(
            entityManager,
            componentManager);

        Components = new ComponentStore(
            entityManager,
            componentManager);

        Queries = new QueryManager(
            componentManager);
    }

    public EntityBuilder CreateEntity()
    {
        var entity = Entities.Create();
        return new EntityBuilder(entity, Components);
    }
}