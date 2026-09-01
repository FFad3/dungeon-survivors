using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.Worlds.ECS;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds;

public sealed class World
{
    private readonly WorldState _worldState = new();
    private readonly EventStore _events = new();

    public Query Query() => _worldState.CreateQuery();
    public EntityRef CreateEntity() => new(_worldState, _worldState.Create());
    public EntityRef GetRef(Entity entity) => new(_worldState, entity);

    /// <summary>
    /// Frame-scoped event stream. Writes land in a buffer that is swapped once per
    /// frame, so a reader sees a stable snapshot of what happened in the previous
    /// frame while producers keep appending to the next one.
    /// </summary>
    public IEventStore Events => _events;

    /// <summary>Swaps the event buffers. Driven by the loop, once per frame.</summary>
    internal void CommitEvents() => _events.Commit();
}
