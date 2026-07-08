using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

/// <summary>
/// Emitted once per overlapping pair, per frame, by <see cref="CollisionDetectionSystem"/>.
/// This is the decoupling point: physics knows nothing about damage, pickups or
/// portals — any gameplay system just reads <c>world.Events&lt;CollisionEvent&gt;()</c>
/// and reacts to the pairs it cares about.
/// </summary>
public readonly record struct CollisionEvent(Entity A, Entity B);
