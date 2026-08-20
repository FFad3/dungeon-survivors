using DungeonSurvivors.Engine.Worlds2.ECS;
using DungeonSurvivors.Engine.Worlds2.ECS.Entities;
using DungeonSurvivors.Engine.Worlds2.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds2;

public sealed class World
{
    private readonly WorldState _worldState = new();

    public Query Query() => _worldState.CreateQuery();
    public EntityRef Create() => new(_worldState, _worldState.Create());
}