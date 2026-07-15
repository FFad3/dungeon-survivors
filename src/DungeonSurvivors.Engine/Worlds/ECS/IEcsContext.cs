using DungeonSurvivors.Engine.Worlds.ECS.Actors;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsContext
{
    IActorRegistry Actors { get; }

    IComponentStore Components { get; }

    IQueryService Queries { get; }
    ActorBuilder CreateActor();
}