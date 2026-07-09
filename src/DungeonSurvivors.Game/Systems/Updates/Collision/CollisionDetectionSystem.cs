using System;
using System.Numerics;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Updates.Collision;

/// <summary>
/// Finds which bodies overlap this frame. It does two things and only these two:
/// records the overlapping pairs into the shared <see cref="CollisionBuffer"/> (for the
/// resolver to push apart), and — for pairs whose masks agree — emits a
/// <see cref="CollisionEvent"/> for gameplay. It never moves anything.
/// </summary>
public sealed class CollisionDetectionSystem : IUpdateSystem
{
    // The four "forward" neighbours (E, SW, S, SE). Their opposites are reached when the
    // other cell takes its turn, so every adjacent-cell pair is tested exactly once — no
    // need to sweep all eight neighbours and dedupe afterwards.
    private static readonly (int Dx, int Dy)[] ForwardNeighbours =
    {
        (1, 0), (-1, 1), (0, 1), (1, 1),
    };

    // Bodies without a CollisionMask report against everyone (preserves "emit for all").
    private static readonly CollisionMask DefaultMask =
        new() { Layer = CollisionLayers.All, Reports = CollisionLayers.All };

    private readonly CollisionBuffer _buffer;
    private readonly FlatSpatialGrid _grid;

    public CollisionDetectionSystem(CollisionBuffer buffer, FlatSpatialGrid grid)
    {
        _buffer = buffer;
        _grid = grid;
    }

    public void Update(World world, in UpdateContext context)
    {
        _buffer.Clear();
        Gather(world);
        Detect(world);
    }

    /// Snapshot every collidable into the shared buffer. We iterate the Collider storage
    /// contiguously (entities + radii dense, no per-entity type lookup) and fetch the rest
    /// through storage handles resolved once. Invariant: a collidable always has Transform2D.
    private void Gather(World world)
    {
        var colliders = world.View<Collider2D>();
        var transforms = world.Lookup<Transform2D>();
        var statics = world.Lookup<PlayerTag>();
        var masks = world.Lookup<CollisionMask>();

        for (int i = 0; i < colliders.Count; i++)
        {
            var entity = colliders.EntityAt(i);
            var mask = masks.TryGet(entity, out var m) ? m : DefaultMask;

            _buffer.Bodies.Add(new Body
            {
                Entity = entity,
                Position = transforms.Get(entity).Position,
                Radius = colliders.ComponentAt(i).Radius,
                // TODO: replace the PlayerTag proxy with a dedicated StaticBody tag.
                IsStatic = statics.Has(entity),
                Layer = mask.Layer,
                Reports = mask.Reports,
            });
        }
    }

    /// Broad phase buckets the bodies into the grid; then each cell only has to be paired
    /// with itself and its forward neighbours. Narrow phase confirms the true overlaps
    /// inline — no candidate list, no second pass.
    private void Detect(World world)
    {
        var bodies = CollectionsMarshal.AsSpan(_buffer.Bodies);
        _grid.Build(bodies);

        foreach (var cell in _grid.OccupiedCells)
        {
            var here = _grid.BodiesInCell(cell);
            PairWithinCell(world, bodies, here);

            var (col, row) = _grid.CoordsOf(cell);
            foreach (var (dx, dy) in ForwardNeighbours)
            {
                if (!_grid.TryLinear(col + dx, row + dy, out var neighbour))
                    continue;

                var there = _grid.BodiesInCell(neighbour);
                if (there.Length > 0)
                    PairAcrossCells(world, bodies, here, there);
            }
        }
    }

    private void PairWithinCell(World world, ReadOnlySpan<Body> bodies, ReadOnlySpan<int> members)
    {
        for (int a = 0; a < members.Length; a++)
            for (int b = a + 1; b < members.Length; b++)
                TryContact(world, bodies, members[a], members[b]);
    }

    private void PairAcrossCells(World world, ReadOnlySpan<Body> bodies,
        ReadOnlySpan<int> here, ReadOnlySpan<int> there)
    {
        foreach (var i in here)
            foreach (var j in there)
                TryContact(world, bodies, i, j);
    }

    /// Narrow phase for one pair: on a real circle overlap, record it for the resolver and
    /// — only when both masks agree — raise the gameplay event.
    private void TryContact(World world, ReadOnlySpan<Body> bodies, int i, int j)
    {
        _buffer.Checks++;

        ref readonly var a = ref bodies[i];
        ref readonly var b = ref bodies[j];

        var radiusSum = a.Radius + b.Radius;
        if (Vector2.DistanceSquared(a.Position, b.Position) >= radiusSum * radiusSum)
            return;

        _buffer.Pairs.Add(new Pair(i, j));

        if ((a.Reports & b.Layer) != 0 && (b.Reports & a.Layer) != 0)
            world.Emit(new CollisionEvent(a.Entity, b.Entity));
    }
}
