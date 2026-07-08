using System.Collections.Generic;
using System.Numerics;
using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

/// <summary>
/// Per-frame scratch space shared between <see cref="CollisionDetectionSystem"/>
/// (which fills it) and <see cref="CollisionResolutionSystem"/> (which consumes it).
/// Passed to both systems as the same instance so the two halves of the pipeline
/// exchange data in-frame — no event-queue latency inside physics.
/// Reused every frame, so the collision pipeline allocates nothing in steady state.
/// </summary>
public sealed class CollisionBuffer
{
    /// Flat snapshot of every collidable body, taken once per frame by detection.
    public readonly List<Body> Bodies = new();

    /// Indices into <see cref="Bodies"/> for pairs found overlapping this frame.
    public readonly List<Pair> Pairs = new();

    /// Diagnostics: narrow-phase pair tests performed this frame (for the debug overlay).
    public int Checks;

    public void Clear()
    {
        Bodies.Clear();
        Pairs.Clear();
        Checks = 0;
    }
}

public struct Body
{
    public Entity Entity;
    public Vector2 Position;
    public float Radius;
    public bool IsStatic;

    // Set by the resolver when this body is actually moved, so Scatter only writes the
    // transforms that changed instead of every collidable.
    public bool Dirty;

    // Snapshot of CollisionMask, so the detector gates events without touching the ECS.
    public uint Layer;
    public uint Reports;
}

/// A confirmed overlap, stored as indices into <see cref="CollisionBuffer.Bodies"/>.
public readonly record struct Pair(int A, int B);
