using DungeonSurvivors.Engine.Lifetimes;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds.ECS.Commands;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Advances every attacker's swing and spawns the hitbox when it goes live.
/// </summary>
/// <remarks>
/// One machine for everyone. The player and the enemies differ only in what sets
/// <see cref="AttackState.Requested"/> and in the layers their weapon puts on the
/// hitbox; the phases, the timing and the spawn are shared. An enemy that
/// telegraphs is the same code as a player that commits to a swing, which is
/// exactly what makes the fight legible from both sides.
/// </remarks>
public sealed class AttackSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var deltaTime = context.DeltaTime;
        var commands = context.World.Commands;

        foreach (var attacker in context.World.Query()
                     .With<AttackState>()
                     .With<WeaponStats>()
                     .With<Transform2D>()
                     .With<Facing>())
        {
            ref var state = ref attacker.Get<AttackState>();
            ref readonly var weapon = ref attacker.Get<WeaponStats>();

            if (state.Cooldown > 0f)
                state.Cooldown -= deltaTime;

            switch (state.Phase)
            {
                case AttackPhase.Ready:
                    if (state.Requested && state.Cooldown <= 0f)
                        Enter(ref state, AttackPhase.Windup, weapon.Windup);

                    break;

                case AttackPhase.Windup:
                    if (Elapsed(ref state, deltaTime))
                    {
                        Enter(ref state, AttackPhase.Active, weapon.Active);
                        Spawn(commands, attacker, in weapon);
                    }

                    break;

                case AttackPhase.Active:
                    if (Elapsed(ref state, deltaTime))
                        Enter(ref state, AttackPhase.Recovery, weapon.Recovery);

                    break;

                case AttackPhase.Recovery:
                    if (Elapsed(ref state, deltaTime))
                    {
                        state.Phase = AttackPhase.Ready;
                        state.PhaseTime = 0f;
                        state.Cooldown = weapon.Cooldown;
                    }

                    break;
            }

            // Consumed either way. A request that survives the frame it was made
            // in fires several phases later and reads as input lag.
            state.Requested = false;
        }
    }

    private static void Enter(ref AttackState state, AttackPhase phase, float duration)
    {
        state.Phase = phase;
        state.PhaseTime = MathF.Max(duration, 0f);
    }

    private static bool Elapsed(ref AttackState state, float deltaTime)
    {
        state.PhaseTime -= deltaTime;
        return state.PhaseTime <= 0f;
    }

    /// <summary>
    /// Puts a sensor in front of the attacker for the length of the active window.
    /// </summary>
    /// <remarks>
    /// It does not follow the attacker afterwards, and that is deliberate: the
    /// swing lands where it was aimed when it started. Committing to a direction
    /// is what separates this from a hitbox that smears around the player.
    ///
    /// The spawn goes through the command buffer because this runs inside a query
    /// over tables a new entity would reshuffle.
    /// </remarks>
    private static void Spawn(EntityCommandBuffer commands, EntityRef attacker, in WeaponStats weapon)
    {
        var origin = attacker.Get<Transform2D>().Position;
        var facing = attacker.Get<Facing>().Direction;

        commands.CreateEntity()
            .Set(new Transform2D { Position = origin + facing * weapon.Reach })
            .Set(new CircleCollider { Radius = weapon.HitboxRadius })
            .Set(new CollisionFilter
            {
                Layer = weapon.HitboxLayer,
                // Nothing. A swing reports, it never pushes — knockback is applied
                // deliberately by the hit system, with the weapon's own strength.
                CollidesWith = 0u,
                Notifies = weapon.HitboxNotifies,
            })
            .Set(new Sensor())
            .Set(Lifetime.Of(weapon.Active))
            .Set(new AttackHitbox
            {
                Owner = attacker.Entity,
                Damage = weapon.Damage,
                Knockback = weapon.Knockback,
                HitInvulnerability = weapon.HitInvulnerability,
                HitStagger = weapon.HitStagger,
            });
    }
}
