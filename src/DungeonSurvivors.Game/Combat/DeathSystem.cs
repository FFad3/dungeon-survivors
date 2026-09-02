using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Removes everything that has run out of health.
/// </summary>
/// <remarks>
/// This is the pattern the command buffer exists for. Destroying from inside the
/// query would swap the last row into the slot the loop is about to leave, and
/// the entity that landed there is never visited — with two corpses side by side,
/// one of them quietly survives.
/// </remarks>
public sealed class DeathSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var commands = context.World.Commands;

        foreach (var entity in context.World.Query().With<Health>())
        {
            if (entity.Get<Health>().Current <= 0f)
                commands.Destroy(entity.Entity);
        }
    }
}
