using System.Drawing;
using System.Numerics;

namespace DungeonSurvivors.Game;

#region Physics

public struct Transform2D
{
    public Vector2 Position;
}

public struct Velocity2D
{
    public Vector2 Value;
}

public struct MoveInput2D
{
    public Vector2 Direction;
}

public struct MoveSpeed
{
    public float Value;
}

public struct Collider2D
{
    public float Radius;
}

/// <summary>
/// Gates which collisions raise a <c>CollisionEvent</c> for gameplay. Physics separation
/// still applies to every overlap; this only decides who gets an event, so e.g. enemies
/// push each other apart without flooding the event queue with enemy-enemy contacts.
/// A pair reports when both sides list the other's layer: both masks must agree.
/// </summary>
public struct CollisionMask
{
    public uint Layer;   // which layer this body occupies (usually a single bit)
    public uint Reports; // raise an event only against bodies on these layers
}

public static class CollisionLayers
{
    public const uint None = 0u;
    public const uint All = ~0u;
    public const uint Player = 1u << 0;
    public const uint Enemy = 1u << 1;
}

#endregion

#region Tags

public struct EnemyTag
{
}

public struct PlayerTag
{
}

#endregion

#region Visuals

public struct Rectangle2D
{
    public Vector2 Size;
    public Color Color;
    public int Layer;
}

#endregion