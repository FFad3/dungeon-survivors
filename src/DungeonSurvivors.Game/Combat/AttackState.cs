namespace DungeonSurvivors.Game.Combat;

public enum AttackPhase
{
    /// <summary>Idle and able to start a swing, once the cooldown has run out.</summary>
    Ready,

    /// <summary>Telegraphing. Nothing is live yet.</summary>
    Windup,

    /// <summary>The hitbox exists and is reporting contacts.</summary>
    Active,

    /// <summary>Committed. The swing is over but the attacker cannot act yet.</summary>
    Recovery,
}

/// <summary>
/// Where an attacker is in its swing. Driven by <see cref="AttackSystem"/>;
/// filled in by whatever decides to attack — player input or enemy AI.
/// </summary>
public struct AttackState
{
    public AttackPhase Phase;

    /// <summary>Seconds left in the current phase.</summary>
    public float PhaseTime;

    /// <summary>Seconds left before another swing may start.</summary>
    public float Cooldown;

    /// <summary>
    /// Set by an input or AI system to ask for a swing. Consumed on the same
    /// frame — a request held across phases would fire long after it was made and
    /// read as input lag.
    /// </summary>
    public bool Requested;

    /// <summary>True while the attacker is committed and should not steer.</summary>
    public readonly bool IsCommitted => Phase is AttackPhase.Windup or AttackPhase.Active or AttackPhase.Recovery;
}
