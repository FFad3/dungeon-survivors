using System.Numerics;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Utils;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Physics;

/// <summary>
/// Finds overlapping colliders and resolves them: an impulse to correct velocity,
/// a positional nudge to remove the remaining penetration.
/// </summary>
/// <remarks>
/// Runs in <see cref="UpdateStage.FixedUpdate"/>, after integration. A solver
/// tuned for one step size behaves differently at another, so a frame spike must
/// not be allowed to change how deep bodies interpenetrate.
///
/// The step gathers bodies into flat arrays, buckets them with
/// <see cref="BroadPhaseGrid"/>, solves, and writes back. Reaching into the ECS
/// per pair would cost two dictionary lookups per component access, and the
/// solver touches each body many times per frame.
/// </remarks>
public sealed class CollisionSystem : ISystem
{
    // One pass can shove a body out of one neighbour and straight into another,
    // so the pass is repeated. Relaxation converges rather than solving exactly.
    private const int SolverIterations = 4;

    // Penetration this shallow is left alone. Without the tolerance, resting
    // bodies are nudged apart and back every step and visibly buzz.
    private const float Slop = 0.01f;

    // Removing the whole overlap at once turns a deep contact into a catapult.
    private const float CorrectionRate = 0.8f;

    private readonly BroadPhaseGrid _grid = new();
    private readonly List<ContactEvent> _contacts = [];

    // Position and radius are the only things the narrow phase reads, so they sit
    // in their own arrays and stay dense. Everything else is touched only once a
    // pair actually overlaps, which is rare.
    private Vector2[] _positions = [];
    private float[] _radii = [];
    private BodyData[] _bodies = [];
    private int _count;

    /// <summary>
    /// Overlaps as they were at the start of the last <see cref="Step"/>, before any
    /// correction. Valid until the next step; the same set goes to <c>World.Events</c>.
    /// </summary>
    public ReadOnlySpan<ContactEvent> Contacts => CollectionsMarshal.AsSpan(_contacts);

    /// <summary>Bodies considered by the last step.</summary>
    public int BodyCount => _count;

    public void Update(in SystemUpdateContext context) => Step(context.World);

    public void Step(World world)
    {
        using (Profiler.Measure("Collision.Gather"))
            Collect(world);

        using (Profiler.Measure("Collision.Broad"))
            _grid.Build(_positions.AsSpan(0, _count), _radii.AsSpan(0, _count));

        using (Profiler.Measure("Collision.Solve"))
            Solve();

        using (Profiler.Measure("Collision.Scatter"))
            Scatter();

        using (Profiler.Measure("Collision.Publish"))
            Publish(world);
    }

    private void Collect(World world)
    {
        _count = 0;

        foreach (var entity in world.Query().With<Transform2D>().With<CircleCollider>())
        {
            EnsureCapacity(_count + 1);

            var isDynamic = entity.Has<RigidBody2D>();
            var body = isDynamic ? entity.Get<RigidBody2D>() : default;
            var filter = entity.Has<CollisionFilter>()
                ? entity.Get<CollisionFilter>()
                : CollisionFilter.Everything;

            _positions[_count] = entity.Get<Transform2D>().Position;
            _radii[_count] = entity.Get<CircleCollider>().Radius;

            _bodies[_count] = new BodyData
            {
                Ref = entity,
                Velocity = body.Velocity,
                // No RigidBody2D means static, and static means infinite mass.
                InverseMass = isDynamic ? body.InverseMass : 0f,
                Restitution = body.Restitution,
                Layer = filter.Layer,
                CollidesWith = filter.CollidesWith,
                Notifies = filter.Notifies,
                IsSensor = entity.Has<Sensor>(),
                IsDynamic = isDynamic,
            };

            _count++;
        }
    }

    private void Solve()
    {
        _contacts.Clear();

        var cells = _grid.OccupiedCells;

        // Detection reads the world exactly as it arrived. Contacts and impulses
        // both come from here, before a single position has been touched — fold
        // them into the relaxation and the reported set would depend on the order
        // pairs happened to be visited, because an early correction can shove a
        // pair into an overlap that was not there at the start of the step.
        Detect(cells);

        // Relaxation is deliberately Gauss-Seidel: each pass reads the positions
        // the previous corrections produced, which is what makes it converge in a
        // handful of iterations instead of dozens.
        for (var iteration = 0; iteration < SolverIterations; iteration++)
            if (!Relax(cells))
                return;
    }

    private void Detect(ReadOnlySpan<int> cells)
    {
        foreach (var cell in cells)
        {
            var here = _grid.BodiesIn(cell);

            for (var a = 0; a < here.Length; a++)
            for (var b = a + 1; b < here.Length; b++)
                Inspect(here[a], here[b]);

            foreach (var (offsetX, offsetY) in BroadPhaseGrid.Neighbours)
            {
                if (!_grid.TryNeighbour(cell, offsetX, offsetY, out var neighbour))
                    continue;

                var there = _grid.BodiesIn(neighbour);

                foreach (var i in here)
                foreach (var j in there)
                    Inspect(i, j);
            }
        }
    }

    private bool Relax(ReadOnlySpan<int> cells)
    {
        var moved = false;

        foreach (var cell in cells)
        {
            var here = _grid.BodiesIn(cell);

            for (var a = 0; a < here.Length; a++)
            for (var b = a + 1; b < here.Length; b++)
                moved |= Separate(here[a], here[b]);

            foreach (var (offsetX, offsetY) in BroadPhaseGrid.Neighbours)
            {
                if (!_grid.TryNeighbour(cell, offsetX, offsetY, out var neighbour))
                    continue;

                var there = _grid.BodiesIn(neighbour);

                foreach (var i in here)
                foreach (var j in there)
                    moved |= Separate(i, j);
            }
        }

        return moved;
    }

    /// Records the contact and settles the velocities. Never moves anything.
    private void Inspect(int i, int j)
    {
        if (!Collision2D.CircleVsCircle(_positions[i], _radii[i], _positions[j], _radii[j], out var contact))
            return;

        ref var a = ref _bodies[i];
        ref var b = ref _bodies[j];

        if (Reports(in a, in b))
            RecordContact(i, j, in contact);

        if (!Interacts(in a, in b))
            return;

        var totalInverseMass = a.InverseMass + b.InverseMass;

        // Two statics overlapping is a level-design problem, not a physics one.
        if (totalInverseMass <= 0f)
            return;

        ApplyImpulse(ref a, ref b, contact.Normal, totalInverseMass);
    }

    /// Removes part of the overlap. Returns whether anything actually moved, so a
    /// settled crowd stops iterating instead of burning the remaining passes.
    private bool Separate(int i, int j)
    {
        if (!Collision2D.CircleVsCircle(_positions[i], _radii[i], _positions[j], _radii[j], out var contact))
            return false;

        ref var a = ref _bodies[i];
        ref var b = ref _bodies[j];

        if (!Interacts(in a, in b))
            return false;

        var totalInverseMass = a.InverseMass + b.InverseMass;

        if (totalInverseMass <= 0f)
            return false;

        var depth = MathF.Max(contact.Penetration - Slop, 0f);

        if (depth <= 0f)
            return false;

        // Heavier bodies give way less: the correction splits by inverse mass, so
        // an immovable one — inverse mass zero — does not move at all.
        var correction = contact.Normal * (depth / totalInverseMass * CorrectionRate);

        _positions[i] -= correction * a.InverseMass;
        _positions[j] += correction * b.InverseMass;

        return true;
    }

    private static void ApplyImpulse(ref BodyData a, ref BodyData b, Vector2 normal, float totalInverseMass)
    {
        var approach = Vector2.Dot(b.Velocity - a.Velocity, normal);

        // Zero or positive means they are already drifting apart. Pushing them
        // again would create energy out of nothing and the pile would explode.
        if (approach >= 0f)
            return;

        var restitution = MathF.Min(a.Restitution, b.Restitution);
        var impulse = normal * (-(1f + restitution) * approach / totalInverseMass);

        a.Velocity -= impulse * a.InverseMass;
        b.Velocity += impulse * b.InverseMass;
    }

    /// A sensor detects and reports but is never pushed, and both masks have to
    /// agree before a pair is treated as solid.
    private static bool Interacts(in BodyData a, in BodyData b)
        => !a.IsSensor
           && !b.IsSensor
           && (a.CollidesWith & b.Layer) != 0
           && (b.CollidesWith & a.Layer) != 0;

    private static bool Reports(in BodyData a, in BodyData b)
        => (a.Notifies & b.Layer) != 0 && (b.Notifies & a.Layer) != 0;

    /// Anchored halfway through the overlap, and taken before any correction —
    /// afterwards the bodies no longer overlap and the midpoint means nothing.
    private void RecordContact(int i, int j, in Contact2D contact)
        => _contacts.Add(new ContactEvent(
            _bodies[i].Ref.Entity,
            _bodies[j].Ref.Entity,
            _positions[i] + contact.Normal * (_radii[i] - contact.Penetration * 0.5f),
            contact.Normal,
            contact.Penetration));

    private void Scatter()
    {
        for (var i = 0; i < _count; i++)
        {
            ref var body = ref _bodies[i];

            body.Ref.Get<Transform2D>().Position = _positions[i];

            if (body.IsDynamic)
                body.Ref.Get<RigidBody2D>().Velocity = body.Velocity;
        }
    }

    private void Publish(World world)
    {
        foreach (var contact in CollectionsMarshal.AsSpan(_contacts))
            world.Events.Emit(contact);
    }

    private void EnsureCapacity(int required)
    {
        if (_positions.Length >= required)
            return;

        var capacity = Math.Max(required, Math.Max(_positions.Length * 2, 64));

        Array.Resize(ref _positions, capacity);
        Array.Resize(ref _radii, capacity);
        Array.Resize(ref _bodies, capacity);
    }

    /// Everything the solver needs once a pair actually overlaps. Kept out of the
    /// narrow-phase arrays so the common case — no overlap — touches less memory.
    private struct BodyData
    {
        public EntityRef Ref;
        public Vector2 Velocity;
        public float InverseMass;
        public float Restitution;
        public uint Layer;
        public uint CollidesWith;
        public uint Notifies;
        public bool IsSensor;
        public bool IsDynamic;
    }
}
