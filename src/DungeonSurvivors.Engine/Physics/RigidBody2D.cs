using System.Numerics;

namespace DungeonSurvivors.Engine.Physics;

public struct RigidBody2D
{
    public Vector2 Velocity;

    /// <summary>1 / mass. Zero means immovable.</summary>
    public float InverseMass;

    /// <summary>0 keeps no energy on impact, 1 keeps all of it.</summary>
    public float Restitution;

    /// <summary>Fraction of velocity kept per second; 0 means no drag.</summary>
    public float LinearDamping;

    public static RigidBody2D WithMass(float mass, float restitution = 0f) => new()
    {
        InverseMass = mass > 0f ? 1f / mass : 0f,
        Restitution = restitution,
    };
}
