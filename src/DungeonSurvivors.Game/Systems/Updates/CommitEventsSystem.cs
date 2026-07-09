using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Swaps the event double-buffer once per frame, making everything emitted so far
/// visible to <c>world.Events&lt;T&gt;()</c>. Position it in the schedule AFTER every
/// system that emits and BEFORE every system that reads, so reactions observe this
/// frame's events, not last frame's. With a single commit per frame, keep to one rule:
/// producers left of it, consumers right of it.
/// </summary>
public sealed class CommitEventsSystem : IUpdateSystem
{
    public void Update(World world, in UpdateContext context) => world.CommitEvents();
}
