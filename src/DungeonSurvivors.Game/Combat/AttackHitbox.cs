using System.Runtime.CompilerServices;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// A live swing: a sensor entity that reports contacts for as long as it exists,
/// carrying what to do to whatever it touches.
/// </summary>
/// <remarks>
/// The hit list is the point of this component. A hitbox lives across several
/// fixed steps, so it reports a contact against the same target on every one of
/// them; without remembering who it has already hit, a single swing does its
/// damage four or five times over. That is the detail that quietly ruins combat
/// feel — the numbers look reasonable and everything just dies too fast.
///
/// The list is a fixed inline buffer rather than a set, so a swing costs no
/// allocation. Beyond <see cref="HitBuffer.Length"/> distinct targets further
/// hits are refused: missing a hit is a far smaller sin than hitting twice.
/// </remarks>
public struct AttackHitbox
{
    /// <summary>Who swung. Excluded from its own hitbox.</summary>
    public Entity Owner;

    public float Damage;
    public float Knockback;
    public float HitInvulnerability;
    public float HitStagger;

    public int HitCount;
    public HitBuffer Hits;

    /// <summary>
    /// Registers a target as hit by this swing. Returns false if it was already
    /// hit, or if the buffer is full.
    /// </summary>
    public bool TryMarkHit(Entity target)
    {
        for (var i = 0; i < HitCount; i++)
        {
            if (Hits[i] == target)
                return false;
        }

        if (HitCount >= HitBuffer.Length)
            return false;

        Hits[HitCount] = target;
        HitCount++;

        return true;
    }
}

/// <summary>Fixed-size inline storage for the targets one swing has already hit.</summary>
[InlineArray(Length)]
public struct HitBuffer
{
    public const int Length = 8;

    private Entity _element;
}
