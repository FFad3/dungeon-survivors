using DungeonSurvivors.Engine.Worlds.ECS;
using DungeonSurvivors.Engine.Worlds.Events;

namespace DungeonSurvivors.Engine.Worlds;

public class World : IWorld
{
    private readonly WorldEvents _events = new();
    public IWorldEvents Events => _events;
    public IEcsContext Ecs { get; } = new EcsContext();

    internal void CommitEvents() => _events.Commit();
}