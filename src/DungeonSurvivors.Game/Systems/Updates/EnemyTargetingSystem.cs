using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Sets MovesInput2d for each enemy
/// </summary>
public class EnemyTargetingSystem : IUpdateSystem
{
    private const float MinDistanceSquared = 0.0001f;

    public void Update(World world, in UpdateContext context)
    {
        var player = GetFirstPlayer(world);

        if (player == Entity.None)
            return;

        if (!world.Has<Transform2D>(player))
            return;

        ref var playerTransform = ref world.Get<Transform2D>(player);
        var playerPosition = playerTransform.Position;

        world.ForEach<EnemyTag, Transform2D, MoveInput2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var moveInput2D = ref world.Get<MoveInput2D>(entity);

            var direction = CalculateDirection(playerPosition, transform.Position);
            moveInput2D.Direction = direction;
        });
    }

    private Vector2 CalculateDirection(Vector2 target, Vector2 source)
    {
        var toDestination = target - source;

        return toDestination.LengthSquared() > MinDistanceSquared
            ? Vector2.Normalize(toDestination)
            : Vector2.Zero;
    }

    private Entity GetFirstPlayer(World world)
    {
        foreach (var player in world.Query<PlayerTag>())
            return player;

        return Entity.None;
    }
}

/// <summary>
/// Sets MovesInput2d for each enemy
/// </summary>
public class WalkingAroundSystem : IUpdateSystem
{
    private const float MinDistanceSquared = 0.0001f;

    public void Update(World world, in UpdateContext context)
    {
        var player = GetFirstPlayer(world);

        if (player == Entity.None)
            return;

        if (!world.Has<Transform2D>(player))
            return;

        ref var playerTransform = ref world.Get<Transform2D>(player);
        var playerPosition = playerTransform.Position;

        world.ForEach<EnemyTag, Transform2D, MoveInput2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var moveInput2D = ref world.Get<MoveInput2D>(entity);

            var direction = CalculateDirection(playerPosition, transform.Position);
            moveInput2D.Direction = direction;
        });
    }

    private Vector2 CalculateDirection(Vector2 target, Vector2 source)
    {
        var toDestination = target - source;

        return toDestination.LengthSquared() > MinDistanceSquared
            ? Vector2.Normalize(toDestination)
            : Vector2.Zero;
    }

    private Entity GetFirstPlayer(World world)
    {
        foreach (var player in world.Query<PlayerTag>())
            return player;

        return Entity.None;
    }
}