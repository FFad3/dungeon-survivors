using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

public static class WorldCollisionExtensions
{
    /// <summary>
    /// Tries to interpret a <see cref="CollisionEvent"/> as a "<typeparamref name="TA"/>
    /// touched <typeparamref name="TB"/>" pair, regardless of which side each entity
    /// landed on in the event. On success, <paramref name="a"/> is the entity carrying
    /// <typeparamref name="TA"/> and <paramref name="b"/> the one carrying
    /// <typeparamref name="TB"/>, so callers never have to guess which is which.
    /// </summary>
    /// <example>
    /// <code>
    /// foreach (var e in world.Events&lt;CollisionEvent&gt;())
    ///     if (world.Match&lt;PlayerTag, PortalTag&gt;(e, out var player, out var portal))
    ///         Teleport(world, player, portal);
    /// </code>
    /// </example>
    public static bool Match<TA, TB>(this World world, CollisionEvent e, out Entity a, out Entity b)
        where TA : struct
        where TB : struct
    {
        if (world.Has<TA>(e.A) && world.Has<TB>(e.B))
        {
            (a, b) = (e.A, e.B);
            return true;
        }

        if (world.Has<TA>(e.B) && world.Has<TB>(e.A))
        {
            (a, b) = (e.B, e.A);
            return true;
        }

        (a, b) = (Entity.None, Entity.None);
        return false;
    }
}
