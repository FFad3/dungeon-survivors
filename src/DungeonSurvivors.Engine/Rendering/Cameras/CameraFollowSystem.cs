using System.Numerics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

/// <summary>
/// Moves every following camera toward its target.
/// </summary>
/// <remarks>
/// Runs late, after everything that moves the target, so the camera never lags a
/// frame behind for reasons other than its own smoothing.
///
/// The smoothing is exponential rather than a plain lerp on delta time: a lerp
/// factor of "speed * dt" changes character with the frame rate, and combat that
/// was tuned at 144fps would feel different at 60.
/// </remarks>
public sealed class CameraFollowSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var world = context.World;
        var deltaTime = context.DeltaTime;

        foreach (var camera in world.Query().With<Transform2D>().With<CameraFollow>())
        {
            ref readonly var follow = ref camera.Get<CameraFollow>();

            var target = world.GetRef(follow.Target);

            if (!target.IsAlive() || !target.Has<Transform2D>())
                continue;

            var destination = target.Get<Transform2D>().Position;
            ref var transform = ref camera.Get<Transform2D>();

            transform.Position = follow.Smoothing <= 0f
                ? destination
                : Vector2.Lerp(
                    transform.Position,
                    destination,
                    1f - MathF.Exp(-follow.Smoothing * deltaTime));
        }
    }
}
