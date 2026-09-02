using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Lifetimes;

/// <summary>
/// Counts every <see cref="Lifetime"/> down and destroys what has expired.
/// </summary>
/// <remarks>
/// The destroy goes through the command buffer rather than happening here: this
/// is running inside a query over the very tables a destroy would reshuffle.
/// </remarks>
public sealed class LifetimeSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var deltaTime = context.DeltaTime;
        var commands = context.World.Commands;

        foreach (var entity in context.World.Query().With<Lifetime>())
        {
            ref var lifetime = ref entity.Get<Lifetime>();
            lifetime.Remaining -= deltaTime;

            if (lifetime.Remaining <= 0f)
                commands.Destroy(entity.Entity);
        }
    }
}
