using System.Numerics;
using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

public struct Velocity2D : IComponent
{
    public Vector2 Value;
}

public sealed class MovementSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var dt = context.DeltaTime;
        context.GameWorld.Query()
            .ForEach((ReadOnlySpan<Entity> entities, Span<Transform2D> transforms, Span<Velocity2D> velocities) =>
            {
                for (int i = 0; i < entities.Length; i++)
                {
                    ref var transform = ref transforms[i];
                    ref readonly var velocity = ref velocities[i];
                    transform.Position += velocity.Value * dt;
                }
            });
    }
}


public struct BallTag : IComponent
{
}

public sealed class BallSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var halfWidth = context.WindowInfo.Width / 2;
        var halfHeight = context.WindowInfo.Height / 2;


        context.GameWorld.Query()
            .With<BallTag>()
            .ForEach((ReadOnlySpan<Entity> entities, Span<Transform2D> transforms, Span<Velocity2D> velocities) =>
            {
                for (int i = 0; i < entities.Length; i++)
                {
                    ref var transform = ref transforms[i];
                    ref var velocity = ref velocities[i];

                    if (transform.Position.X > halfWidth)
                    {
                        transform.Position.X = halfWidth;
                        velocity.Value.X = -MathF.Abs(velocity.Value.X);
                    }
                    else if (transform.Position.X < -halfWidth)
                    {
                        transform.Position.X = -halfWidth;
                        velocity.Value.X = MathF.Abs(velocity.Value.X);
                    }

                    if (transform.Position.Y > halfHeight)
                    {
                        transform.Position.Y = halfHeight;
                        velocity.Value.Y = -MathF.Abs(velocity.Value.Y);
                    }
                    else if (transform.Position.Y < -halfHeight)
                    {
                        transform.Position.Y = -halfHeight;
                        velocity.Value.Y = MathF.Abs(velocity.Value.Y);
                    }
                }
            });
    }
}