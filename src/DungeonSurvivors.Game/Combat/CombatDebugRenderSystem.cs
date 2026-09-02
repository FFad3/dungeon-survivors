using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Game.Player;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Draws the state of the fight: bodies, health, attack phases and live hitboxes.
/// </summary>
/// <remarks>
/// This is a tuning instrument, not placeholder art. Combat timing is invisible
/// in the numbers — you cannot tell a 0.45s wind-up from a 0.2s one by reading
/// the struct, but you can see it, and more importantly you can see whether the
/// hitbox appears where the swing was aimed. The wind-up preview matters most:
/// it draws where the attack is about to land, which is exactly the information
/// a telegraph is supposed to convey.
/// </remarks>
public sealed class CombatDebugRenderSystem : IRenderSystem
{
    private const int Layer = 2000;

    private static readonly Color PlayerColor = Color.FromArgb(90, 170, 255);
    private static readonly Color EnemyColor = Color.FromArgb(230, 90, 90);
    private static readonly Color WindupColor = Color.FromArgb(255, 205, 60);
    private static readonly Color ActiveColor = Color.FromArgb(255, 80, 40);
    private static readonly Color RecoveryColor = Color.FromArgb(120, 120, 120);
    private static readonly Color HealthBackColor = Color.FromArgb(60, 20, 20);
    private static readonly Color HealthColor = Color.FromArgb(80, 220, 110);
    private static readonly Color InvulnerableColor = Color.White;

    public void Execute(World world, IRenderQueue commands)
    {
        DrawBodies(world, commands);
        DrawAttackStates(world, commands);
        DrawLiveHitboxes(world, commands);
        DrawHealthBars(world, commands);
    }

    private static void DrawBodies(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<CircleCollider>().With<Health>())
        {
            var position = entity.Get<Transform2D>().Position;
            var radius = entity.Get<CircleCollider>().Radius;

            // Flashing white on invulnerability is the cheapest possible hit
            // feedback, and it reads instantly.
            var invulnerable = entity.Has<Invulnerability>() && entity.Get<Invulnerability>().IsActive;

            var color = invulnerable
                ? InvulnerableColor
                : entity.Has<PlayerTag>() ? PlayerColor : EnemyColor;

            // An outline, not a disc: the sprite has to stay visible underneath,
            // and the ring is still the honest picture of what the solver uses.
            commands.Enqueue(new DrawCircleLinesCommand(new Circle2D(position, radius), color), Layer);
        }
    }

    private static void DrawAttackStates(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query()
                     .With<Transform2D>()
                     .With<AttackState>()
                     .With<WeaponStats>()
                     .With<Facing>())
        {
            ref readonly var state = ref entity.Get<AttackState>();

            if (state.Phase == AttackPhase.Ready)
                continue;

            var position = entity.Get<Transform2D>().Position;
            ref readonly var weapon = ref entity.Get<WeaponStats>();

            var color = state.Phase switch
            {
                AttackPhase.Windup => WindupColor,
                AttackPhase.Active => ActiveColor,
                _ => RecoveryColor,
            };

            // A ring around the attacker: which phase it is in, at a glance.
            commands.Enqueue(
                new DrawCircleLinesCommand(new Circle2D(position, 22f), color),
                Layer + 2);

            // During the wind-up, show where the swing is about to land.
            if (state.Phase != AttackPhase.Windup)
                continue;

            var facing = entity.Get<Facing>().Direction;

            commands.Enqueue(
                new DrawCircleLinesCommand(
                    new Circle2D(position + facing * weapon.Reach, weapon.HitboxRadius),
                    WindupColor),
                Layer + 2);
        }
    }

    private static void DrawLiveHitboxes(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<AttackHitbox>().With<CircleCollider>())
        {
            commands.Enqueue(
                new DrawCircleCommand(
                    new Circle2D(
                        entity.Get<Transform2D>().Position,
                        entity.Get<CircleCollider>().Radius),
                    Color.FromArgb(110, 255, 90, 40)),
                Layer + 3);
        }
    }

    private static void DrawHealthBars(World world, IRenderQueue commands)
    {
        const float width = 30f;
        const float height = 4f;

        foreach (var entity in world.Query().With<Transform2D>().With<Health>().With<CircleCollider>())
        {
            ref readonly var health = ref entity.Get<Health>();
            var position = entity.Get<Transform2D>().Position;

            // Clear the sprite where there is one; the collider is much smaller
            // than the art, so anchoring to it puts the bar across the chest.
            var art = entity.Has<CharacterVisual>() ? entity.Get<CharacterVisual>().Art : null;

            var clearance = art is null
                ? entity.Get<CircleCollider>().Radius
                : art.Size.Y * 0.5f;

            var top = position.Y - clearance - 4f;
            var left = position.X - width / 2f;

            commands.Enqueue(
                new DrawRectangleCommand(new Rectangle2D(left, top, width, height), HealthBackColor),
                Layer + 4);

            commands.Enqueue(
                new DrawRectangleCommand(
                    new Rectangle2D(left, top, width * health.Fraction, height),
                    HealthColor),
                Layer + 5);
        }
    }
}
