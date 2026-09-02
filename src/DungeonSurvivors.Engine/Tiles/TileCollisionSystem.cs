using System.Numerics;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Tiles;

/// <summary>
/// Keeps circular bodies out of solid tiles.
/// </summary>
/// <remarks>
/// The map is not made of entities, so it cannot go through
/// <see cref="CollisionSystem"/> — that one only knows circle against circle. A
/// body instead tests the handful of cells its own bounds cover, which is a
/// constant amount of work per body no matter how large the map grows. Turning a
/// dungeon's walls into collider entities would put thousands of static circles
/// through the broad phase every step to find the same few contacts.
///
/// Runs in <see cref="UpdateStage.FixedUpdate"/> after the solver, for the reason
/// the arena box used to: untangling a crowd is free to shove a body through a
/// wall, and this is what puts it back.
/// </remarks>
public sealed class TileCollisionSystem : ISystem
{
    /// Overlap this shallow is left alone, so a body resting against a wall is not
    /// nudged out and back every step.
    private const float Slop = 0.001f;

    private readonly RefAction<Transform2D, RigidBody2D, CircleCollider> _resolve;

    private TileMap _map = null!;

    public TileCollisionSystem()
    {
        // Bound once. A lambda closing over the map would allocate a delegate every
        // frame, and this runs at the fixed step.
        _resolve = Resolve;
    }

    public void Update(in SystemUpdateContext context) => Step(context.World);

    public void Step(World world)
    {
        if (!TileMapRef.TryFind(world, out _map))
            return;

        // Static bodies have no RigidBody2D and are placed deliberately; a body
        // with one is being driven and can be pushed into a wall.
        world.Query()
            .With<Transform2D>()
            .With<RigidBody2D>()
            .With<CircleCollider>()
            .ForEach(_resolve);
    }

    private void Resolve(ref Transform2D transform, ref RigidBody2D body, ref CircleCollider collider)
    {
        var radius = collider.Radius;

        if (radius <= 0f)
            return;

        var extent = new Vector2(radius);
        var min = _map.ToGrid(transform.Position - extent);
        var max = _map.ToGrid(transform.Position + extent);

        for (var y = min.Y; y <= max.Y; y++)
        for (var x = min.X; x <= max.X; x++)
        {
            if (!_map.IsSolid(x, y))
                continue;

            // Each cell reads the position the previous ones produced. That is what
            // resolves an inside corner: the first wall pushes the body out along
            // one axis, the second sees the moved body and finishes the job.
            Separate(x, y, radius, ref transform.Position, ref body.Velocity);
        }
    }

    private void Separate(int x, int y, float radius, ref Vector2 position, ref Vector2 velocity)
    {
        var cell = _map.CellBounds(x, y);

        var left = cell.X;
        var top = cell.Y;
        var right = cell.X + cell.Width;
        var bottom = cell.Y + cell.Height;

        var closest = new Vector2(
            Math.Clamp(position.X, left, right),
            Math.Clamp(position.Y, top, bottom));

        // How far the centre lies outside the cell on each axis. Zero means the
        // centre is level with the cell there, so the contact is on a face rather
        // than a corner.
        var offsetX = position.X - closest.X;
        var offsetY = position.Y - closest.Y;

        Vector2 normal;
        float depth;

        if (offsetX == 0f && offsetY == 0f)
        {
            // The centre is inside the tile, so the closest point on the square is
            // the centre itself and there is no direction to push along. Leave by
            // the nearest face instead — the shortest way out of the wall.
            var toCenter = position - new Vector2((left + right) * 0.5f, (top + bottom) * 0.5f);

            var exitX = cell.Width * 0.5f + radius - MathF.Abs(toCenter.X);
            var exitY = cell.Height * 0.5f + radius - MathF.Abs(toCenter.Y);

            if (exitX <= exitY)
            {
                normal = new Vector2(MathF.CopySign(1f, toCenter.X), 0f);
                depth = exitX;
            }
            else
            {
                normal = new Vector2(0f, MathF.CopySign(1f, toCenter.Y));
                depth = exitY;
            }
        }
        else
        {
            var distanceSquared = offsetX * offsetX + offsetY * offsetY;

            if (distanceSquared >= radius * radius)
                return;

            // A surface this tile shares with a solid neighbour is on the inside of
            // a wall, not on its face. Pushing off it would catch a body sliding
            // along the wall at every seam between cells — the classic tilemap snag,
            // and on a corner it would shove the body sideways out of the wall it is
            // running along. Whichever neighbour lies toward the body owns the
            // contact instead.
            if (offsetX != 0f && _map.IsSolid(offsetX < 0f ? x - 1 : x + 1, y))
                return;

            if (offsetY != 0f && _map.IsSolid(x, offsetY < 0f ? y - 1 : y + 1))
                return;

            var distance = MathF.Sqrt(distanceSquared);

            normal = new Vector2(offsetX, offsetY) / distance;
            depth = radius - distance;
        }

        if (depth <= Slop)
            return;

        position += normal * depth;

        // Only the part of the velocity heading into the wall is cancelled; what is
        // left runs along it, which is what makes a body slide past a corner rather
        // than stop dead against it.
        var into = Vector2.Dot(velocity, normal);

        if (into < 0f)
            velocity -= normal * into;
    }
}
