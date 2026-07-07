using System;
using System.Collections.Generic;
using System.Numerics;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Keeps circular bodies from overlapping by pushing intersecting pairs apart.
/// Runs as an iterative relaxation solver: each pass nudges every overlapping
/// pair a little, and repeating the pass lets dense piles settle without jitter.
/// Players (<see cref="PlayerTag"/>) are immovable; enemies get pushed out.
/// </summary>
public sealed class CollisionSystem : IUpdateSystem
{
    // A single pass can shove a body back into one it was already separated from,
    // so we relax over several passes to converge. 8 is plenty for tight crowds.
    private const int SolverIterations = 8;
    private const float MinDistanceSquared = 0.0001f;

    // Flat snapshot of the bodies, reused across frames to avoid per-frame garbage.
    private readonly List<Body> _bodies = new();

    public void Update(World world, float deltaTime)
    {
        Gather(world);
        Solve();
        Scatter(world);
    }

    /// Snapshot every collidable into a contiguous buffer, resolving component
    /// lookups (position, radius, immovability) exactly once per entity.
    /// zbiera dane z ECS do bufora
    private void Gather(World world)
    {
        _bodies.Clear();
        foreach (var entity in world.Query<Transform2D, Collider2D>())
        {
            _bodies.Add(new Body
            {
                Entity = entity,
                Position = world.Get<Transform2D>(entity).Position,
                Radius = world.Get<Collider2D>(entity).Radius,
                IsStatic = world.Has<PlayerTag>(entity),
            });
        }
    }
    
    /// Liczy rozsuwanie na buforze
    private void Solve()
    {
        var bodies = CollectionsMarshal.AsSpan(_bodies);
        for (int pass = 0; pass < SolverIterations; pass++)
            ResolveAllPairs(bodies);
    }

    ////zapisuje wyniki z powrotem do ECS
    private void Scatter(World world)
    {
        foreach (var body in _bodies)
            world.Get<Transform2D>(body.Entity).Position = body.Position;
    }

    // Potencjalnie jak bedziemy chcieli wiecej przeciwnikow (w tysiacach) to jest do wypierdolenia/ przepisania
    private static void ResolveAllPairs(Span<Body> bodies)
    {
        for (int i = 0; i < bodies.Length; i++)
            for (int j = i + 1; j < bodies.Length; j++)
                ResolvePair(ref bodies[i], ref bodies[j]);
    }

    private static void ResolvePair(ref Body a, ref Body b)
    {
        if (a.IsStatic && b.IsStatic)
            return;

        var delta = b.Position - a.Position;
        var radiusSum = a.Radius + b.Radius;
        var distanceSquared = delta.LengthSquared();
        if (distanceSquared >= radiusSum * radiusSum)
            return;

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
    }

    /// Split the correction: an immovable body stays put and its partner takes
    /// the full push; two dynamic bodies share it evenly.
    private static void PushApart(ref Body a, ref Body b, Vector2 normal, float penetration)
    {
        if (a.IsStatic)
        {
            b.Position += normal * penetration;
        }
        else if (b.IsStatic)
        {
            a.Position -= normal * penetration;
        }
        else
        {
            var half = normal * (penetration * 0.5f);
            a.Position -= half;
            b.Position += half;
        }
    }

    private struct Body
    {
        public Entity Entity;
        public Vector2 Position;
        public float Radius;
        public bool IsStatic;
    }
}
