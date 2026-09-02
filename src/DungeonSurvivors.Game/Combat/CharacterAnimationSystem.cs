using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Drives each character's sprite from its state: the swing while committed, the
/// run cycle while moving, the still for the current facing otherwise.
/// </summary>
/// <remarks>
/// The simulation leads and the animation follows. The swing clip is stretched to
/// fit windup + active + recovery, so retuning a weapon re-times its animation and
/// the art can never disagree with when the hitbox is live. The run cycle is paced
/// by actual speed, so a shambling zombie and a sprinting warrior do not share a
/// cadence and nothing moonwalks.
///
/// Runs after <see cref="AttackSystem"/> so the phase is current, and before
/// <see cref="SpriteAnimationSystem"/>, which advances whatever clip is set here.
/// </remarks>
public sealed class CharacterAnimationSystem : ISystem
{
    /// Below this speed a character is standing, not running.
    private const float MovingSpeed = 8f;

    public void Update(in SystemUpdateContext context)
    {
        foreach (var entity in context.World.Query()
                     .With<CharacterVisual>()
                     .With<SpriteRenderer>()
                     .With<SpriteAnimator>()
                     .With<Facing>())
        {
            var art = entity.Get<CharacterVisual>().Art;

            if (art is null)
                continue;

            var facing = entity.Get<Facing>().Direction;

            ref var animator = ref entity.Get<SpriteAnimator>();
            ref var renderer = ref entity.Get<SpriteRenderer>();

            if (IsSwinging(entity, out var swingDuration))
            {
                // Switch is a no-op once the clip is playing, so calling it every
                // frame is safe; the clip is cleared when idle, which is what lets
                // the next swing restart from frame zero.
                animator.Switch(art.Attack);
                animator.Speed = art.Attack.TotalDuration / swingDuration;
                renderer.FlipX = false;
                continue;
            }

            if (IsRunning(entity, out var playbackSpeed)
                && art.TryRun(facing, out var run, out var flipX))
            {
                animator.Switch(run!);
                animator.Speed = playbackSpeed;
                renderer.FlipX = flipX;
                continue;
            }

            animator.Playing = false;
            animator.Clip = null;
            renderer.FlipX = false;
            renderer.Sprite = art.Still(facing);
        }
    }

    private static bool IsSwinging(EntityRef entity, out float swingDuration)
    {
        swingDuration = 1f;

        if (!entity.Has<AttackState>() || !entity.Has<WeaponStats>())
            return false;

        if (!entity.Get<AttackState>().IsCommitted)
            return false;

        ref readonly var weapon = ref entity.Get<WeaponStats>();
        swingDuration = MathF.Max(weapon.Windup + weapon.Active + weapon.Recovery, 0.0001f);

        return true;
    }

    /// <summary>
    /// Whether the character is running, and how fast the cycle should play.
    /// </summary>
    /// <remarks>
    /// A staggered character is being knocked around, not running, so it holds its
    /// still — which is most of what sells a hit reaction.
    /// </remarks>
    private static bool IsRunning(EntityRef entity, out float playbackSpeed)
    {
        playbackSpeed = 1f;

        if (entity.Has<Stagger>() && entity.Get<Stagger>().IsActive)
            return false;

        if (!entity.Has<RigidBody2D>())
            return false;

        var speed = entity.Get<RigidBody2D>().Velocity.Length();

        if (speed < MovingSpeed)
            return false;

        if (entity.Has<MoveSpeed>())
        {
            var reference = entity.Get<MoveSpeed>().Value;

            if (reference > 0f)
                playbackSpeed = Math.Clamp(speed / reference, 0.5f, 2f);
        }

        return true;
    }
}
