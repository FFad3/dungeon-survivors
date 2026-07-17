using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsWorld
{
    IActorManager Actors { get; }
    IComponentStore Components { get; }
    IQueryService Queries { get; }
    ActorBuilder CreateActor();
}

public class EcsWorld : IEcsWorld
{
    public IActorManager Actors { get; }
    public IComponentStore Components { get; }
    public IQueryService Queries { get; }

    internal EcsWorld()
    {
        var entityManager = new ActorPool();
        var componentManager = new ComponentManager();

        Actors = new ActorManager(entityManager, componentManager);
        Components = new ComponentStore(entityManager, componentManager);
        Queries = new QueryManager(componentManager);
    }

    public ActorBuilder CreateActor()
    {
        var entity = Actors.Create();
        return new ActorBuilder(entity, Components);
    }
}