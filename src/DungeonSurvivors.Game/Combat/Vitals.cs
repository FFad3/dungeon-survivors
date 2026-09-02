namespace DungeonSurvivors.Game.Combat;

/// <summary>Hit points. At or below zero the entity is removed by the death system.</summary>
public struct Health
{
    public float Current;
    public float Max;

    public readonly float Fraction => Max <= 0f ? 0f : Math.Clamp(Current / Max, 0f, 1f);

    public static Health Of(float max) => new() { Current = max, Max = max };
}

/// <summary>
/// Seconds of immunity left after being hit.
/// </summary>
/// <remarks>
/// Without this a hitbox that overlaps across several steps, or two attackers
/// landing together, deletes the player instantly. It is also what makes a
/// dodge worth attempting.
/// </remarks>
public struct Invulnerability
{
    public float Remaining;

    public readonly bool IsActive => Remaining > 0f;
}

/// <summary>
/// Seconds of hit reaction left, during which the entity does not steer itself.
/// </summary>
/// <remarks>
/// This is what lets knockback survive. Movement systems write velocity every
/// frame, so an impulse applied by a hit would be overwritten before physics
/// ever saw it; while staggered they leave the body alone and the solver's
/// damping carries the push out.
/// </remarks>
public struct Stagger
{
    public float Remaining;

    public readonly bool IsActive => Remaining > 0f;
}

/// <summary>Movement speed in world units per second.</summary>
public struct MoveSpeed
{
    public float Value;
}

/// <summary>
/// The direction the entity is pointing, as a unit vector. Attacks are placed
/// along it, so it is kept separate from velocity — an entity keeps facing where
/// it last aimed while standing still or being knocked back.
/// </summary>
public struct Facing
{
    public System.Numerics.Vector2 Direction;

    public static Facing South => new() { Direction = new System.Numerics.Vector2(0f, 1f) };
}
