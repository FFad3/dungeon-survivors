namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Collision layers for the combat demo.
/// </summary>
/// <remarks>
/// Bodies collide; attacks only report. Keeping attack hitboxes on their own
/// layers with an empty CollidesWith mask is what stops a swing from shoving the
/// thing it hits — the knockback is applied deliberately by the hit system, not
/// as a side effect of the solver.
/// </remarks>
public static class CombatLayers
{
    public const uint Player = 1u << 0;
    public const uint Enemy = 1u << 1;
    public const uint PlayerAttack = 1u << 2;
    public const uint EnemyAttack = 1u << 3;
}
