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
    private const float MaxRange = 200f;
    public void Update(in SystemUpdateContext context)
    {
        var count = 0;
        foreach (var entity in context.World.Query().With<BallTag>())
        {
            ref var transform = ref entity.Get<Transform2D>();
            ref var velocity = ref entity.Get<Velocity2D>();

            if (transform.Position.X > MaxRange)
            {
                transform.Position.X = MaxRange;
                velocity.Value.X = -MathF.Abs(velocity.Value.X);
            }
            else if (transform.Position.X < -MaxRange)
            {
                transform.Position.X = -MaxRange;
                velocity.Value.X = MathF.Abs(velocity.Value.X);
            }

            if (transform.Position.Y > MaxRange)
            {
                transform.Position.Y = MaxRange;
                velocity.Value.Y = -MathF.Abs(velocity.Value.Y);
            }
            else if (transform.Position.Y < -MaxRange)
            {
                transform.Position.Y = -MaxRange;
                velocity.Value.Y = MathF.Abs(velocity.Value.Y);
            }

            count++;
        }

        Console.WriteLine($"{count} balls");
    }
}