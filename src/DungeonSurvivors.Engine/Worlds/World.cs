using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.Worlds.ECS;

namespace DungeonSurvivors.Engine.Worlds;

public interface IWorldContext
{
    IEventStore Events { get; }
    IEcsWorld Ecs { get; }
}

internal interface IWorldRuntime : IWorldContext
{
    void EndFrame();
}

internal sealed class World : IWorldRuntime
{
    private readonly EventStore _events = new();
    private readonly EcsWorld _ecs = new();
    public IEventStore Events => _events;
    public IEcsWorld Ecs => _ecs;

    public void EndFrame() => _events.Commit();
}
