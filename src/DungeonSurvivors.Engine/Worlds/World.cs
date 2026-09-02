using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.Worlds.ECS;
using DungeonSurvivors.Engine.Worlds.ECS.Commands;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds;

public sealed class World
{
    private readonly WorldState _worldState = new();
    private readonly EventStore _events = new();
    private readonly EntityCommandBuffer _commands = new();

    public Query Query() => _worldState.CreateQuery();
    public EntityRef CreateEntity() => new(_worldState, _worldState.Create());
    public EntityRef GetRef(Entity entity) => new(_worldState, entity);

    /// <summary>
    /// Frame-scoped event stream. Writes land in a buffer that is swapped once per
    /// frame, so a reader sees a stable snapshot of what happened in the previous
    /// frame while producers keep appending to the next one.
    /// </summary>
    public IEventStore Events => _events;

    /// <summary>
    /// Structural changes recorded during a stage and applied between stages.
    /// Creating or destroying an entity from inside a query would reshuffle the
    /// tables that query is walking; this is how systems ask for it safely.
    /// </summary>
    public EntityCommandBuffer Commands => _commands;

    /// <summary>Swaps the event buffers. Driven by the loop, once per frame.</summary>
    internal void CommitEvents() => _events.Commit();

    /// <summary>Applies buffered structural changes. Driven by the loop, after each stage.</summary>
    internal void PlaybackCommands() => _commands.Playback(this);
}
