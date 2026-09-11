using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.ECS.Queries;

namespace DungeonSurvivors.Engine.GameWorlds;

public sealed class GameWorld
{
    private readonly World _world = new();
    public QueryBuilder Query() => _world.Query();
    public EntityBuilder CreateEntity() => _world.CreateEntity();
    public EntityRef GetRef(Entity entity) => _world.GetRef(entity);
}