using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsContext
{
    IEntityRegistry Entities { get; }

    IComponentStore Components { get; }

    IQueryService Queries { get; }
    EntityBuilder CreateEntity();
}