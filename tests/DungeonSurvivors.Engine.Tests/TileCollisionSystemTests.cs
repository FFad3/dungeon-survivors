using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Tiles;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Tests;

/// <summary>
/// Covers <see cref="TileCollisionSystem"/>: getting a body out of a wall, keeping
/// the part of its motion that runs along one, and not catching on the seams
/// between cells.
/// </summary>
/// <remarks>
/// The maps here are 5x5 of 32-unit cells centred on the origin, so cell (2, 2) is
/// the square from (-16, -16) to (16, 16) and the arithmetic in each test can be
/// read without running it.
/// </remarks>
internal static class TileCollisionSystemTests
{
    private const float CellSize = 32f;

    public static void BodyOverlappingAWallIsPushedOut()
    {
        var (world, map) = Level();
        map[2, 2] = TileMapTests.Wall;

        // Eight units into the wall's lower face: the body should end up exactly a
        // radius clear of it.
        var body = Body(world, new Vector2(0f, 24f), radius: 12f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(0f, PositionOf(body).X);
        Check.Approximately(28f, PositionOf(body).Y);
    }

    public static void BodyOnOpenFloorIsLeftAlone()
    {
        var (world, _) = Level();
        var body = Body(world, new Vector2(5f, -7f), radius: 12f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(5f, PositionOf(body).X);
        Check.Approximately(-7f, PositionOf(body).Y);
    }

    /// The motion into the wall is cancelled; the motion along it is not. That is
    /// the difference between sliding past a corner and stopping dead on it.
    public static void OnlyTheVelocityIntoTheWallIsCancelled()
    {
        var (world, map) = Level();
        map[2, 2] = TileMapTests.Wall;

        var body = Body(world, new Vector2(0f, 24f), radius: 12f);
        body.Get<RigidBody2D>().Velocity = new Vector2(50f, -30f);

        new TileCollisionSystem().Step(world);

        var velocity = body.Get<RigidBody2D>().Velocity;

        Check.Approximately(50f, velocity.X);
        Check.Approximately(0f, velocity.Y);
    }

    /// Velocity already heading away is left alone — cancelling it would glue a
    /// body to the wall it is trying to leave.
    public static void VelocityAwayFromTheWallSurvives()
    {
        var (world, map) = Level();
        map[2, 2] = TileMapTests.Wall;

        var body = Body(world, new Vector2(0f, 24f), radius: 12f);
        body.Get<RigidBody2D>().Velocity = new Vector2(0f, 40f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(40f, body.Get<RigidBody2D>().Velocity.Y);
    }

    /// A body running along a wall crosses a cell boundary every 32 units. Without
    /// the internal-surface rule the cell it is leaving would claim a corner
    /// contact and shove it off the wall; here it should travel exactly as far as
    /// it was moved.
    public static void SlidingAlongAWallDoesNotSnagOnSeams()
    {
        var (world, map) = Level();

        for (var x = 0; x < map.Width; x++)
            map[x, 2] = TileMapTests.Wall;

        var system = new TileCollisionSystem();
        var body = Body(world, new Vector2(-60f, 26f), radius: 12f);

        for (var step = 0; step < 40; step++)
        {
            // Two units into the wall each step, so every step is a real contact
            // rather than a body floating clear of it.
            ref var transform = ref body.Get<Transform2D>();
            transform.Position.X += 3f;
            transform.Position.Y = 26f;

            system.Step(world);

            Check.Approximately(28f, PositionOf(body).Y, 1e-3f, $"Step {step} left the wall face.");
        }

        Check.Approximately(60f, PositionOf(body).X, 1e-3f, "The slide lost ground to a seam.");
    }

    /// Deep inside rock the closest point on the cell is the body's own centre, so
    /// there is no contact normal to use. It leaves by the nearest face.
    public static void BodyInsideAWallLeavesByTheNearestFace()
    {
        var (world, map) = Level();
        map[2, 2] = TileMapTests.Wall;

        // Left of the cell's centre and level with it: the way out is straight left.
        var body = Body(world, new Vector2(-10f, 0f), radius: 6f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(-22f, PositionOf(body).X);
        Check.Approximately(0f, PositionOf(body).Y);
    }

    /// Nothing outside the map is walkable, which is what makes the border a wall
    /// without a ring of tiles having to be generated to say so.
    public static void TheMapBorderStopsABody()
    {
        var (world, _) = Level();

        // Cell (0, 0) starts at -80; a body at -76 is four units past the edge.
        var body = Body(world, new Vector2(-76f, 0f), radius: 12f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(-68f, PositionOf(body).X);
    }

    /// A body with no RigidBody2D was placed, not driven. Moving it would drag
    /// props and static scenery around behind the level designer's back.
    public static void BodiesWithoutARigidBodyAreIgnored()
    {
        var (world, map) = Level();
        map[2, 2] = TileMapTests.Wall;

        var prop = world.CreateEntity()
            .Set(new Transform2D { Position = new Vector2(0f, 24f) })
            .Set(new CircleCollider { Radius = 12f });

        new TileCollisionSystem().Step(world);

        Check.Approximately(24f, PositionOf(prop).Y);
    }

    /// No map, no walls. The system runs on worlds that have not generated one yet
    /// — the first frame of the game is exactly that.
    public static void AWorldWithoutAMapIsLeftAlone()
    {
        var world = new World();
        var body = Body(world, new Vector2(3f, 4f), radius: 10f);

        new TileCollisionSystem().Step(world);

        Check.Approximately(3f, PositionOf(body).X);
        Check.Approximately(4f, PositionOf(body).Y);
    }

    /// <summary>A 5x5 floor with the map hung on an entity, as the game does it.</summary>
    private static (World World, TileMap Map) Level()
    {
        var world = new World();
        var map = TileMap.Centered(5, 5, CellSize, TileMapTests.TwoTiles);

        map.Fill(TileMapTests.Floor);
        world.CreateEntity().Set(new TileMapRef { Map = map });

        return (world, map);
    }

    private static EntityRef Body(World world, Vector2 position, float radius)
        => world.CreateEntity()
            .Set(new Transform2D { Position = position })
            .Set(new CircleCollider { Radius = radius })
            .Set(RigidBody2D.WithMass(1f));

    private static Vector2 PositionOf(EntityRef entity) => entity.Get<Transform2D>().Position;
}
