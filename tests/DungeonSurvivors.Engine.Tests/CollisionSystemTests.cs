using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Tests;

/// <summary>
/// Covers <see cref="CollisionSystem"/> against a real <see cref="World"/>: who it
/// picks up, how mass splits the correction, what filters and sensors suppress,
/// and whether the grid agrees with an exhaustive search.
/// </summary>
internal static class CollisionSystemTests
{
    /// Relaxation removes a fixed fraction of the overlap per pass, so four passes
    /// leave a sliver rather than a clean touch. Tolerance covers that sliver.
    private const float Settled = 0.05f;

    public static void DynamicPairEndsUpAlmostTouching()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(0f, 0f), 5f);
        var b = Dynamic(world, new Vector2(6f, 0f), 5f);

        new CollisionSystem().Step(world);

        Check.Approximately(10f, Vector2.Distance(PositionOf(a), PositionOf(b)), Settled);
    }

    public static void SeparateBodiesAreLeftAlone()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(0f, 0f), 1f);
        var b = Dynamic(world, new Vector2(60f, 40f), 1f);

        new CollisionSystem().Step(world);

        Check.Approximately(0f, PositionOf(a).X);
        Check.Approximately(60f, PositionOf(b).X);
    }

    /// A collider with no RigidBody2D is static, and static means infinite mass:
    /// the correction splits by inverse mass, so it takes none of the push.
    public static void StaticBodyDoesNotMove()
    {
        var world = new World();
        var wall = Static(world, new Vector2(0f, 0f), 5f);
        var body = Dynamic(world, new Vector2(6f, 0f), 5f);

        new CollisionSystem().Step(world);

        Check.Approximately(0f, PositionOf(wall).X, 1e-6f);
        Check.Approximately(10f, Vector2.Distance(PositionOf(wall), PositionOf(body)), Settled);
    }

    /// Two statics overlapping is a level-design problem; the solver leaves them be
    /// rather than dividing by a total inverse mass of zero.
    public static void TwoStaticsAreLeftOverlapping()
    {
        var world = new World();
        var a = Static(world, new Vector2(0f, 0f), 5f);
        var b = Static(world, new Vector2(6f, 0f), 5f);

        new CollisionSystem().Step(world);

        Check.Approximately(0f, PositionOf(a).X, 1e-6f);
        Check.Approximately(6f, PositionOf(b).X, 1e-6f);
    }

    /// Displacement is proportional to inverse mass, so a nine-times heavier body
    /// moves a ninth as far.
    public static void HeavierBodyMovesLess()
    {
        var world = new World();
        var light = Dynamic(world, new Vector2(0f, 0f), 5f, mass: 1f);
        var heavy = Dynamic(world, new Vector2(6f, 0f), 5f, mass: 9f);

        new CollisionSystem().Step(world);

        var lightMoved = MathF.Abs(PositionOf(light).X - 0f);
        var heavyMoved = MathF.Abs(PositionOf(heavy).X - 6f);

        Check.Approximately(9f, lightMoved / heavyMoved, 0.01f);
    }

    /// Equal masses, perfect restitution, head on: the impulse hands each body the
    /// other one's velocity.
    public static void HeadOnImpactExchangesVelocity()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(0f, 0f), 5f, velocity: new Vector2(10f, 0f), restitution: 1f);
        var b = Dynamic(world, new Vector2(9f, 0f), 5f, velocity: new Vector2(-10f, 0f), restitution: 1f);

        new CollisionSystem().Step(world);

        Check.Approximately(-10f, a.Get<RigidBody2D>().Velocity.X, 0.01f);
        Check.Approximately(10f, b.Get<RigidBody2D>().Velocity.X, 0.01f);
    }

    /// A sensor is reported but never pushed — that is the whole point of the tag.
    public static void SensorReportsWithoutSeparating()
    {
        var world = new World();
        var body = Dynamic(world, new Vector2(0f, 0f), 5f);
        var sensor = Dynamic(world, new Vector2(6f, 0f), 5f).Set(new Sensor());

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.Equal(1, collisions.Contacts.Length);
        Check.Approximately(0f, PositionOf(body).X, 1e-6f);
        Check.Approximately(6f, PositionOf(sensor).X, 1e-6f);
    }

    /// Masks must agree both ways. Here they do not, so the pair is still reported
    /// but never separated — enemies that notice each other without colliding.
    public static void FilterSuppressesSeparationButNotReporting()
    {
        var world = new World();

        var a = Dynamic(world, new Vector2(0f, 0f), 5f)
            .Set(new CollisionFilter { Layer = 1u, CollidesWith = 0u, Notifies = ~0u });
        var b = Dynamic(world, new Vector2(6f, 0f), 5f)
            .Set(new CollisionFilter { Layer = 2u, CollidesWith = ~0u, Notifies = ~0u });

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.Equal(1, collisions.Contacts.Length);
        Check.Approximately(0f, PositionOf(a).X, 1e-6f);
        Check.Approximately(6f, PositionOf(b).X, 1e-6f);
    }

    public static void ContactCarriesNormalAndDepth()
    {
        var world = new World();
        Dynamic(world, new Vector2(0f, 0f), 5f);
        Dynamic(world, new Vector2(6f, 0f), 5f);

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.Equal(1, collisions.Contacts.Length);
        Check.Approximately(1f, collisions.Contacts[0].Normal.X);
        Check.Approximately(4f, collisions.Contacts[0].Penetration);
    }

    /// The classic broad-phase bug: a pair that straddles a cell boundary gets
    /// missed. Cells are two radii wide precisely so neighbours are enough.
    public static void BodiesInAdjacentCellsStillCollide()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(9.5f, 0f), 5f);
        var b = Dynamic(world, new Vector2(10.5f, 0f), 5f);

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.Equal(1, collisions.Contacts.Length);
        Check.True(Vector2.Distance(PositionOf(a), PositionOf(b)) > 1f, "The pair was never separated.");
    }

    /// The grid exists to skip pairs, so the thing worth testing is that it skips
    /// only pairs that could not have touched. Compared against exhaustive search
    /// on a fixed seed, mixed radii, spread over many cells.
    public static void GridFindsTheSameContactsAsExhaustiveSearch()
    {
        var world = new World();
        var random = new Random(20260825);

        var positions = new List<Vector2>();
        var radii = new List<float>();

        for (var i = 0; i < 300; i++)
        {
            var radius = 4f + random.NextSingle() * 12f;
            var position = new Vector2(
                (random.NextSingle() * 2f - 1f) * 200f,
                (random.NextSingle() * 2f - 1f) * 200f);

            positions.Add(position);
            radii.Add(radius);
            Dynamic(world, position, radius);
        }

        var expected = 0;
        for (var i = 0; i < positions.Count; i++)
        for (var j = i + 1; j < positions.Count; j++)
            if (Collision2D.CircleVsCircle(positions[i], radii[i], positions[j], radii[j], out _))
                expected++;

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.True(expected > 0, "The fixture produced no overlaps at all.");
        Check.Equal(expected, collisions.Contacts.Length);
    }

    public static void EntitiesWithoutColliderAreIgnored()
    {
        var world = new World();
        var marker = world.CreateEntity().Set(new Transform2D { Position = Vector2.Zero });
        Dynamic(world, new Vector2(0f, 0f), 5f);
        Dynamic(world, new Vector2(1f, 0f), 5f);

        new CollisionSystem().Step(world);

        Check.Approximately(0f, PositionOf(marker).X, 1e-6f);
        Check.Approximately(0f, PositionOf(marker).Y, 1e-6f);
    }

    private static EntityRef Dynamic(
        World world,
        Vector2 position,
        float radius,
        float mass = 1f,
        Vector2 velocity = default,
        float restitution = 0f)
    {
        var body = RigidBody2D.WithMass(mass, restitution);
        body.Velocity = velocity;

        return world.CreateEntity()
            .Set(new Transform2D { Position = position })
            .Set(new CircleCollider { Radius = radius })
            .Set(body);
    }

    private static EntityRef Static(World world, Vector2 position, float radius)
        => world.CreateEntity()
            .Set(new Transform2D { Position = position })
            .Set(new CircleCollider { Radius = radius });

    private static Vector2 PositionOf(EntityRef entity) => entity.Get<Transform2D>().Position;

    /// Gameplay destroys bodies in reaction to contacts, so the next gather has to
    /// cope with entities that are simply gone.
    public static void DestroyedBodyLeavesTheSimulation()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(0f, 0f), 5f);
        Dynamic(world, new Vector2(6f, 0f), 5f);
        Dynamic(world, new Vector2(200f, 200f), 5f);

        var collisions = new CollisionSystem();
        collisions.Step(world);
        Check.Equal(3, collisions.BodyCount);

        a.Destroy();
        collisions.Step(world);

        Check.Equal(2, collisions.BodyCount);
    }

    /// A contact event outlives the entities it names by at least a frame, so a
    /// reader must be able to tell that a handle has gone stale. The registry bumps
    /// a generation on destroy, which is what makes that detectable.
    public static void ContactHandlesGoStaleWhenTheEntityDies()
    {
        var world = new World();
        var a = Dynamic(world, new Vector2(0f, 0f), 5f);
        Dynamic(world, new Vector2(6f, 0f), 5f);

        var collisions = new CollisionSystem();
        collisions.Step(world);

        Check.Equal(1, collisions.Contacts.Length);
        var reported = collisions.Contacts[0].A;

        Check.True(world.GetRef(reported).IsAlive(), "The entity should still be alive before the destroy.");

        a.Destroy();

        Check.False(world.GetRef(reported).IsAlive(), "A handle to a destroyed entity still reports alive.");
    }

    /// Reusing a freed id must not resurrect an old handle — the generation has to
    /// keep them apart, or a stale contact would hit whoever took over the slot.
    public static void RecycledIdDoesNotRevivceAStaleHandle()
    {
        var world = new World();
        var original = Dynamic(world, new Vector2(0f, 0f), 5f).Entity;

        world.GetRef(original).Destroy();
        var replacement = Dynamic(world, new Vector2(0f, 0f), 5f).Entity;

        Check.Equal(original.Id, replacement.Id, "The fixture needs the id to be recycled to be meaningful.");
        Check.False(world.GetRef(original).IsAlive());
        Check.True(world.GetRef(replacement).IsAlive());
    }
}
