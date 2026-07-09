using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

/// <summary>
/// Pushes the overlapping pairs found by <see cref="CollisionDetectionSystem"/> apart.
/// Runs as an iterative relaxation solver: each pass nudges every overlapping pair a
/// little, and repeating the pass lets dense piles settle without jitter. Penetration
/// is recomputed from live positions every pass, so a pair that separates mid-solve
/// simply stops being corrected. Static bodies (<see cref="Body.IsStatic"/>) stay put
/// and their partner takes the full push.
/// </summary>
public sealed class CollisionResolutionSystem : IUpdateSystem
{
    // A single pass can shove a body back into one it was already separated from,
    // so we relax over several passes to converge. 8 is plenty for tight crowds.
    private const int SolverIterations = 8;
    private const float MinDistanceSquared = 0.0001f;

    private readonly CollisionBuffer _buffer;

    public CollisionResolutionSystem(CollisionBuffer buffer) => _buffer = buffer;

    public void Update(World world, in UpdateContext context)
    {
        Solve();
        Scatter(world);
    }

    private void Solve()
    {
        var bodies = CollectionsMarshal.AsSpan(_buffer.Bodies);
        var pairs = CollectionsMarshal.AsSpan(_buffer.Pairs);

        for (int pass = 0; pass < SolverIterations; pass++)
        {
            var moved = false;
            foreach (var pair in pairs)
                moved |= ResolvePair(ref bodies[pair.A], ref bodies[pair.B]);

            // Nothing overlapped this pass — the pile has settled, no point iterating more.
            if (!moved)
                break;
        }
    }

    /// Write the settled positions back to the ECS — only for bodies the solver moved.
    private void Scatter(World world)
    {
        var transforms = world.Lookup<Transform2D>();
        foreach (var body in _buffer.Bodies)
            if (body.Dirty)
                transforms.Get(body.Entity).Position = body.Position;
    }

    /// Returns true if the pair overlapped and was pushed apart.
    private static bool ResolvePair(ref Body a, ref Body b)
    {
        if (a.IsStatic && b.IsStatic)
            return false;

        var delta = b.Position - a.Position;
        var radiusSum = a.Radius + b.Radius;
        var distanceSquared = delta.LengthSquared();
        if (distanceSquared >= radiusSum * radiusSum)
            return false;

        Vector2 normal;
        float penetration;
        if (distanceSquared > MinDistanceSquared)
        {
            var distance = MathF.Sqrt(distanceSquared);
            normal = delta / distance;
            penetration = radiusSum - distance;
        }
        else
        {
            // Centers coincide: eject along a fixed axis to break the tie.
            normal = Vector2.UnitX;
            penetration = radiusSum;
        }

        PushApart(ref a, ref b, normal, penetration);
        return true;
    }

    /// Split the correction: an immovable body stays put and its partner takes the full
    /// push; two dynamic bodies share it evenly. Moved bodies are flagged for write-back.
    private static void PushApart(ref Body a, ref Body b, Vector2 normal, float penetration)
    {
        if (a.IsStatic)
        {
            b.Position += normal * penetration;
            b.Dirty = true;
        }
        else if (b.IsStatic)
        {
            a.Position -= normal * penetration;
            a.Dirty = true;
        }
        else
        {
            var half = normal * (penetration * 0.5f);
            a.Position -= half;
            b.Position += half;
            a.Dirty = true;
            b.Dirty = true;
        }
    }
}
