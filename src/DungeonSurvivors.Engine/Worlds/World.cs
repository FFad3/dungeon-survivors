using DungeonSurvivors.Engine.Worlds.ECS;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds;

public sealed class World
{
    private readonly WorldState _worldState = new();

    public Query Query() => _worldState.CreateQuery();
    public EntityRef CreateEntity() => new(_worldState, _worldState.Create());
    public EntityRef GetRef(Entity entity) => new(_worldState, entity);
}