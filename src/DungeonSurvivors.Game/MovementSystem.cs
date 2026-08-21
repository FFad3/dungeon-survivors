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
        var dt = context.DeltaTime;
        context.World.Query()
            .With<Transform2D>()
            .With<Velocity2D>()
            .ForEach((ref Transform2D transform, ref Velocity2D velocity) => transform.Position += velocity.Value * dt);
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
        
        
        context.World.Query()
            .With<BallTag>()
            .With<Transform2D>()
            .With<Velocity2D>()
            .ForEach((ref Transform2D transform, ref Velocity2D velocity) =>
            {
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
            });
    }
}