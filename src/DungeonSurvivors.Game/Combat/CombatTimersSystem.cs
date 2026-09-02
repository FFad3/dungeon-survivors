using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Counts down the two timers every fighter carries: invulnerability and stagger.
/// </summary>
/// <remarks>
/// Runs before anything reads them, so a hit taken last frame is already
/// reflected in what the player and the AI are allowed to do this frame.
/// </remarks>
public sealed class CombatTimersSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var deltaTime = context.DeltaTime;

        context.World.Query()
            .With<Invulnerability>()
            .With<Stagger>()
            .ForEach((ref Invulnerability invulnerability, ref Stagger stagger) =>
            {
                if (invulnerability.Remaining > 0f)
                    invulnerability.Remaining -= deltaTime;

                if (stagger.Remaining > 0f)
                    stagger.Remaining -= deltaTime;
            });
    }
}
