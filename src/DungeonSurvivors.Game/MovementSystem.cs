using System.Numerics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

public struct Velocity2D
{
    public Vector2 Value;
}

public sealed class MovementSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        foreach (var entity in context.World.Query().With<Transform2D>().With<Velocity2D>())
        {
            ref var transform = ref entity.Get<Transform2D>();

            ref readonly var velocity = ref entity.Get<Velocity2D>();

            transform.Position += velocity.Value * context.DeltaTime;
        }
    }
}


public struct BallTag
{
}

public sealed class BallSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var halfWidth = context.WindowInfo.Width / 2;
        var halfHeight = context.WindowInfo.Height / 2;
        
        foreach (var entity in context.World.Query().With<BallTag>().With<Transform2D>().With<Velocity2D>())
        {
            ref var transform = ref entity.Get<Transform2D>();
            ref var velocity = ref entity.Get<Velocity2D>();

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
    }
}