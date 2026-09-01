using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Game;

/// <summary>
/// Fills the arena with bouncing bodies of mixed size so the solver has something
/// to chew on: radii vary, and mass follows area, so heavy bodies visibly shoulder
/// the light ones aside instead of everything sharing the push evenly.
/// </summary>
public sealed class CollisionDemoSystem : ISystem
{
    private const int BodyCount = 10_000;
    private const float MinRadius = 2f;
    private const float MaxRadius = 5f;
    private const float MaxSpeed = 120f;
    private const float Restitution = 0.85f;

    private bool _spawned;

    public void Update(in SystemUpdateContext context)
    {
        if (_spawned)
            return;

        var halfWidth = context.WindowInfo.Width / 2f;
        var halfHeight = context.WindowInfo.Height / 2f;

        SpawnCamera(context.World);

        for (var i = 0; i < BodyCount; i++)
            SpawnBody(context.World, halfWidth, halfHeight);

        _spawned = true;
    }

    private static void SpawnCamera(World world)
        => world.CreateEntity()
            .Set(new Transform2D { Position = Vector2.Zero })
            .Set(Camera2DComponent.Default)
            .Set(CameraOutputComponent.Default);

    // No renderer component: the collision overlay draws these, so what is on
    // screen is exactly what the solver sees.
    private static void SpawnBody(World world, float halfWidth, float halfHeight)
    {
        var radius = MinRadius + Random.Shared.NextSingle() * (MaxRadius - MinRadius);

        // Mass from area, so a body twice as wide is four times as hard to shove.
        var body = RigidBody2D.WithMass(radius * radius, Restitution);
        body.Velocity = RandomIn(MaxSpeed, MaxSpeed);

        world.CreateEntity()
            .Set(new Transform2D { Position = RandomIn(halfWidth - radius, halfHeight - radius) })
            .Set(new CircleCollider { Radius = radius })
            .Set(body);
    }

    private static Vector2 RandomIn(float extentX, float extentY)
        => new(
            (Random.Shared.NextSingle() * 2f - 1f) * extentX,
            (Random.Shared.NextSingle() * 2f - 1f) * extentY);
}
