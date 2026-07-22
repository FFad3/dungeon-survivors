using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.Worlds.ECS;

namespace DungeonSurvivors.Engine.Worlds;

public interface IWorld
{
    IEcsWorld Actors { get; }
    IEventStore Events { get; }
}

internal sealed class World : IWorld
{
    private readonly EventStore _events = new();
    private readonly EcsWorld _ecsWorld = new();
    public IEventStore Events => _events;
    public IEcsWorld Actors => _ecsWorld;

    internal void AdvanceFrame()
    {
        _events.Commit();
    }
}