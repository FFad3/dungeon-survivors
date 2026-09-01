using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Game;

/// <summary>
/// Keeps the bodies inside the window by reflecting them off its edges.
/// </summary>
/// <remarks>
/// Runs after the collision pass: the solver is free to shove a body through a
/// wall while untangling a crowd, and this is what puts it back. Reflecting with
/// Abs rather than negating matters — a body wedged against the edge would
/// otherwise have its velocity flipped every step and stay stuck there.
/// </remarks>
public sealed class ArenaBoundsSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var halfWidth = context.WindowInfo.Width / 2f;
        var halfHeight = context.WindowInfo.Height / 2f;

        context.World.Query()
            .With<Transform2D>()
            .With<RigidBody2D>()
            .With<CircleCollider>()
            .ForEach((ref Transform2D transform, ref RigidBody2D body, ref CircleCollider collider) =>
            {
                var limitX = halfWidth - collider.Radius;
                var limitY = halfHeight - collider.Radius;

                if (transform.Position.X < -limitX)
                {
                    transform.Position.X = -limitX;
                    body.Velocity.X = MathF.Abs(body.Velocity.X);
                }
                else if (transform.Position.X > limitX)
                {
                    transform.Position.X = limitX;
                    body.Velocity.X = -MathF.Abs(body.Velocity.X);
                }

                if (transform.Position.Y < -limitY)
                {
                    transform.Position.Y = -limitY;
                    body.Velocity.Y = MathF.Abs(body.Velocity.Y);
                }
                else if (transform.Position.Y > limitY)
                {
                    transform.Position.Y = limitY;
                    body.Velocity.Y = -MathF.Abs(body.Velocity.Y);
                }
            });
    }
}
