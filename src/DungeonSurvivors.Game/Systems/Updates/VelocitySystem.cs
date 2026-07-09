using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Changes position based on velocity
/// </summary>
public class VelocitySystem : IUpdateSystem
{
    public void Update(World world, in UpdateContext context)
    {
        var deltaTime = context.DeltaTime;

        world.ForEach<Transform2D, Velocity2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var velocity = ref world.Get<Velocity2D>(entity);
            transform.Position += velocity.Value * deltaTime;
        });
    }
}