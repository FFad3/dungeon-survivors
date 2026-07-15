using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public class EcsContext : IEcsContext
{
    public IActorRegistry Actors { get; }
    public IComponentStore Components { get; }
    public IQueryService Queries { get; }

    internal EcsContext()
    {
        var entityManager = new ActorManager();
        var componentManager = new ComponentManager();

        Actors = new ActorRegistry(
            entityManager,
            componentManager);

        Components = new ComponentStore(
            entityManager,
            componentManager);

        Queries = new QueryManager(
            componentManager);
    }

    public ActorBuilder CreateActor()
    {
        var entity = Actors.Create();
        return new ActorBuilder(entity, Components);
    }
}