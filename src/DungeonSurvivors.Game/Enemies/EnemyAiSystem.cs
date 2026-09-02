using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Game.Combat;
using DungeonSurvivors.Game.Player;

namespace DungeonSurvivors.Game.Enemies;

/// <summary>
/// Chase-and-swing melee AI: idle out of range, close the distance, stop and
/// attack once in reach.
/// </summary>
/// <remarks>
/// It only decides <em>whether</em> to attack; the swing itself runs through the
/// same <see cref="AttackSystem"/> the player uses, so an enemy telegraphs its
/// wind-up exactly the way the player commits to one. That shared machinery is
/// the point — a fight is readable from both sides because both sides work the
/// same way.
///
/// Enemies do not avoid each other. They do not have to: their bodies collide, so
/// the solver spreads the pack out on its own.
/// </remarks>
public sealed class EnemyAiSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var world = context.World;
        var hasPlayer = TryFindPlayer(world, out var playerPosition);

        foreach (var enemy in world.Query()
                     .With<EnemyTag>()
                     .With<EnemyAi>()
                     .With<Transform2D>()
                     .With<RigidBody2D>()
                     .With<Facing>()
                     .With<AttackState>()
                     .With<MoveSpeed>()
                     .With<Stagger>())
        {
            // Knocked back: let the impulse carry rather than steering out of it.
            if (enemy.Get<Stagger>().IsActive)
                continue;

            ref var body = ref enemy.Get<RigidBody2D>();
            ref var state = ref enemy.Get<AttackState>();

            if (state.IsCommitted || !hasPlayer)
            {
                body.Velocity = Vector2.Zero;
                continue;
            }

            ref readonly var ai = ref enemy.Get<EnemyAi>();

            var toPlayer = playerPosition - enemy.Get<Transform2D>().Position;
            var distance = toPlayer.Length();

            if (distance <= 0.0001f || distance > ai.AggroRange)
            {
                body.Velocity = Vector2.Zero;
                continue;
            }

            var direction = toPlayer / distance;
            enemy.Get<Facing>().Direction = direction;

            if (distance <= ai.AttackRange)
            {
                state.Requested = true;
                body.Velocity = Vector2.Zero;
                continue;
            }

            body.Velocity = direction * enemy.Get<MoveSpeed>().Value;
        }
    }

    private static bool TryFindPlayer(World world, out Vector2 position)
    {
        foreach (var player in world.Query().With<PlayerTag>().With<Transform2D>())
        {
            position = player.Get<Transform2D>().Position;
            return true;
        }

        position = Vector2.Zero;
        return false;
    }
}
