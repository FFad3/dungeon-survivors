using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Changes Input + MoveSpeed => Velocity
/// </summary>
public class MoveInputSystem : IUpdateSystem
{
    public void Update(World world, in UpdateContext context)
    {
        world.ForEach<MoveInput2D, MoveSpeed, Velocity2D>(entity =>
        {
            ref var input = ref world.Get<MoveInput2D>(entity);
            ref var speed = ref world.Get<MoveSpeed>(entity);
            ref var velocity = ref world.Get<Velocity2D>(entity);

            var dir = input.Direction;

            if (dir.LengthSquared() > 0.0001f)
                dir = Vector2.Normalize(dir);
            else
                dir = Vector2.Zero;

            velocity.Value = dir * speed.Value;
        });
    }
}