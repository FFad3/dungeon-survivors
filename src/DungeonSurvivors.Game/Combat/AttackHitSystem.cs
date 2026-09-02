using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Turns solver contacts into damage: finds the pairs where one side is a live
/// hitbox and the other has health, and resolves the hit.
/// </summary>
/// <remarks>
/// It reads the contact stream and knows nothing about the solver. The stream is
/// double buffered, so these overlaps happened last frame — around 16ms of
/// latency, which is inside the noise for a melee swing. A contact raised during
/// a hitbox's final step is dropped, because the hitbox is gone by the time it is
/// read; a target that was in the hitbox at all was already hit on an earlier
/// step, so only a target that entered on the very last step misses out.
///
/// Damage is applied here rather than emitted as a command, because writing to a
/// component an entity already has is not a structural change and does not need
/// deferring. <see cref="DamageEvent"/> goes out afterwards as a notification for
/// anything that wants to react.
/// </remarks>
public sealed class AttackHitSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var world = context.World;

        foreach (var contact in world.Events.Read<ContactEvent>())
        {
            // The normal points from A to B, so it is the push direction only when
            // the hitbox turns out to be A.
            if (TryPair(world, contact.A, contact.B, out var hitbox, out var target))
                Resolve(world, hitbox, target, contact.Normal, contact.Point);
            else if (TryPair(world, contact.B, contact.A, out hitbox, out target))
                Resolve(world, hitbox, target, -contact.Normal, contact.Point);
        }
    }

    private static bool TryPair(
        World world,
        Entity candidateHitbox,
        Entity candidateTarget,
        out EntityRef hitbox,
        out EntityRef target)
    {
        hitbox = world.GetRef(candidateHitbox);
        target = world.GetRef(candidateTarget);

        return hitbox.IsAlive()
               && target.IsAlive()
               && hitbox.Has<AttackHitbox>()
               && target.Has<Health>();
    }

    private static void Resolve(
        World world,
        EntityRef hitboxRef,
        EntityRef targetRef,
        Vector2 push,
        Vector2 point)
    {
        ref var hitbox = ref hitboxRef.Get<AttackHitbox>();

        if (hitbox.Owner == targetRef.Entity)
            return;

        if (targetRef.Has<Invulnerability>() && targetRef.Get<Invulnerability>().IsActive)
            return;

        // Once per swing, whatever the solver reports across the active window.
        if (!hitbox.TryMarkHit(targetRef.Entity))
            return;

        ref var health = ref targetRef.Get<Health>();
        health.Current -= hitbox.Damage;

        if (hitbox.Knockback > 0f && targetRef.Has<RigidBody2D>())
            targetRef.Get<RigidBody2D>().Velocity += push * hitbox.Knockback;

        if (targetRef.Has<Invulnerability>())
            targetRef.Get<Invulnerability>().Remaining = hitbox.HitInvulnerability;

        if (targetRef.Has<Stagger>())
            targetRef.Get<Stagger>().Remaining = hitbox.HitStagger;

        world.Events.Emit(new DamageEvent(
            targetRef.Entity,
            hitbox.Owner,
            hitbox.Damage,
            point,
            health.Current <= 0f));
    }
}
