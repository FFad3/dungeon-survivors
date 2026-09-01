namespace DungeonSurvivors.Engine.Physics;

/// <summary>
/// Decides who a body collides with and who it reports about.
/// </summary>
/// <remarks>
/// Separating <see cref="CollidesWith"/> from <see cref="Notifies"/> is what keeps
/// a crowd affordable: enemies push each other apart every frame without flooding
/// the event stream with enemy-on-enemy contacts nobody reads.
///
/// A body with no filter collides with and reports everything. That is convenient
/// and it is a footgun at scale — one forgotten component puts a body in every
/// pair in the world.
/// </remarks>
public struct CollisionFilter
{
    /// <summary>Layers this body belongs to, normally a single bit.</summary>
    public uint Layer;

    /// <summary>Separate from bodies on these layers.</summary>
    public uint CollidesWith;

    /// <summary>Raise a contact event against bodies on these layers.</summary>
    public uint Notifies;

    public static readonly CollisionFilter Everything = new()
    {
        Layer = ~0u,
        CollidesWith = ~0u,
        Notifies = ~0u,
    };
}
public struct Sensor;
