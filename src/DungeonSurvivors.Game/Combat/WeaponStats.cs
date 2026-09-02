namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Everything a swing is made of: how long each phase lasts, where the hitbox
/// goes, and what it does on contact.
/// </summary>
/// <remarks>
/// Timing lives here, in data, and never in the animation. The state machine is
/// the authority on when a hit is live; a clip is played to match and its speed
/// scaled to fit. Bake timing into art instead and every balance tweak becomes a
/// re-export, and any mismatch between the two silently breaks combat.
///
/// A weapon also carries the layers of the hitbox it spawns, which is the only
/// thing distinguishing a player swing from an enemy one — the state machine
/// driving them is the same code.
/// </remarks>
public struct WeaponStats
{
    /// <summary>Telegraph. The wind-up is what makes an attack readable and dodgeable.</summary>
    public float Windup;

    /// <summary>How long the hitbox is live.</summary>
    public float Active;

    /// <summary>Committed time after the swing, during which you cannot act.</summary>
    public float Recovery;

    /// <summary>Idle time before the next swing may start.</summary>
    public float Cooldown;

    /// <summary>Distance from the attacker's center to the hitbox center.</summary>
    public float Reach;

    public float HitboxRadius;

    public float Damage;

    /// <summary>Impulse applied to the target along the contact normal.</summary>
    public float Knockback;

    /// <summary>Seconds the target is immune for after being hit by this weapon.</summary>
    public float HitInvulnerability;

    /// <summary>Seconds the target is staggered for, so the knockback can play out.</summary>
    public float HitStagger;

    /// <summary>Layer the spawned hitbox belongs to.</summary>
    public uint HitboxLayer;

    /// <summary>Layers the spawned hitbox raises contacts against.</summary>
    public uint HitboxNotifies;
}
