namespace DungeonSurvivors.Engine.Lifetimes;

/// <summary>
/// Marks an entity as transient: it is destroyed once <see cref="Remaining"/>
/// runs out. Attack hitboxes, projectiles and effects all live and die by this
/// instead of each system inventing its own timer.
/// </summary>
public struct Lifetime
{
    public float Remaining;

    public static Lifetime Of(float seconds) => new() { Remaining = seconds };
}
