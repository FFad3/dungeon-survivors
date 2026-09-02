namespace DungeonSurvivors.Game.Enemies;

/// <summary>Marks a hostile entity.</summary>
public struct EnemyTag;

/// <summary>The two distances a simple melee enemy needs.</summary>
public struct EnemyAi
{
    /// <summary>Beyond this it ignores the player.</summary>
    public float AggroRange;

    /// <summary>Within this it stops and swings instead of closing.</summary>
    public float AttackRange;
}
