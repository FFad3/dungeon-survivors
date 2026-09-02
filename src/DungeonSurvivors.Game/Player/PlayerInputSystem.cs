using System.Numerics;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Combat;

namespace DungeonSurvivors.Game.Player;

/// <summary>
/// Translates the keyboard into movement and an attack request.
/// </summary>
/// <remarks>
/// Two rules here carry most of the combat feel.
///
/// While committed to a swing the player does not move and does not turn: the
/// attack lands where it was aimed when it started. That commitment is what makes
/// positioning matter and separates this from a game where you steer your damage
/// around.
///
/// While staggered the system does not touch velocity at all. Movement writes
/// velocity every frame, so a knockback impulse would be erased before physics
/// ever integrated it.
/// </remarks>
public sealed class PlayerInputSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var keyboard = context.Input.Keyboard;
        var direction = ReadDirection(keyboard);

        // Held rather than edge-triggered: the cooldown paces the swings, and
        // holding to keep attacking is what the genre expects.
        var attackHeld = keyboard.IsKeyDown(Key.Space);

        foreach (var player in context.World.Query()
                     .With<PlayerTag>()
                     .With<RigidBody2D>()
                     .With<Facing>()
                     .With<AttackState>()
                     .With<MoveSpeed>()
                     .With<Stagger>())
        {
            ref var state = ref player.Get<AttackState>();

            if (attackHeld)
                state.Requested = true;

            if (direction != Vector2.Zero && !state.IsCommitted)
                player.Get<Facing>().Direction = Vector2.Normalize(direction);

            if (player.Get<Stagger>().IsActive)
                continue;

            ref var body = ref player.Get<RigidBody2D>();

            body.Velocity = state.IsCommitted || direction == Vector2.Zero
                ? Vector2.Zero
                : Vector2.Normalize(direction) * player.Get<MoveSpeed>().Value;
        }
    }

    private static Vector2 ReadDirection(KeyboardSnapshot keyboard)
    {
        var direction = Vector2.Zero;

        if (keyboard.IsKeyDown(Key.W) || keyboard.IsKeyDown(Key.Up)) direction.Y -= 1f;
        if (keyboard.IsKeyDown(Key.S) || keyboard.IsKeyDown(Key.Down)) direction.Y += 1f;
        if (keyboard.IsKeyDown(Key.A) || keyboard.IsKeyDown(Key.Left)) direction.X -= 1f;
        if (keyboard.IsKeyDown(Key.D) || keyboard.IsKeyDown(Key.Right)) direction.X += 1f;

        return direction;
    }
}
