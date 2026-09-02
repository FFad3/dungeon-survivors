using DungeonSurvivors.Engine.Tiles;

namespace DungeonSurvivors.Game.Maps;

/// <summary>
/// Carves rooms out of solid rock and joins them with corridors.
/// </summary>
/// <remarks>
/// The oldest dungeon algorithm there is, and it earns its place here for what it
/// gives the fight rather than for the layout: rooms are where a pack can
/// surround you, corridors are where it cannot. That is a decision the player
/// gets to make with their feet, and it exists the moment walls do.
///
/// Rooms are placed by rejection — try a rectangle, drop it if it lands on
/// another. Attempts, not a target count: asking for a fixed number of rooms in a
/// fixed area is how a generator ends up looping forever on a seed that cannot
/// fit them.
/// </remarks>
public sealed class RoomsAndCorridorsGenerator : IMapGenerator
{
    /// <summary>Map size in cells.</summary>
    public int Width { get; init; } = 64;

    public int Height { get; init; } = 44;

    /// <summary>
    /// Cell size in world units. A shade over three player diameters, so a
    /// one-cell gap is a gap and a two-cell corridor is somewhere you can dodge.
    /// </summary>
    public float TileSize { get; init; } = 48f;

    public int RoomAttempts { get; init; } = 60;

    public int MinRoomSize { get; init; } = 5;

    public int MaxRoomSize { get; init; } = 12;

    /// <summary>
    /// Corridor width in cells. One cell is wide enough to walk and too narrow to
    /// fight in — two lets a knockback land somewhere.
    /// </summary>
    public int CorridorWidth { get; init; } = 2;

    public GeneratedMap Generate(int seed)
    {
        var random = new Random(seed);

        var map = TileMap.Centered(Width, Height, TileSize, MapTiles.Set);
        map.Fill(MapTiles.Wall);

        // Rooms land in a random order, so the chain is re-sorted before anything is
        // carved. Joining them as they were placed runs corridors from one end of
        // the map to the other and back, and enough of those turn the rock between
        // the rooms into open ground — a cavern with furniture, not a dungeon.
        var rooms = ChainByProximity(PlaceRooms(map, random));

        // A chain rather than a spanning tree: every room is reachable from the one
        // before it, so the whole map is reachable from the first.
        for (var i = 1; i < rooms.Count; i++)
            Connect(map, rooms[i - 1].Center, rooms[i].Center, random);

        return new GeneratedMap(map, rooms, rooms[0].Center);
    }

    private List<GridRect> PlaceRooms(TileMap map, Random random)
    {
        var rooms = new List<GridRect>();

        for (var attempt = 0; attempt < RoomAttempts; attempt++)
        {
            var width = random.Next(MinRoomSize, MaxRoomSize + 1);
            var height = random.Next(MinRoomSize, MaxRoomSize + 1);

            // The border ring is never carved, so the map always closes: the outer
            // wall is the one thing nothing has to be generated to guarantee.
            if (width > Width - 2 || height > Height - 2)
                continue;

            var candidate = new GridRect(
                random.Next(1, Width - width - 1),
                random.Next(1, Height - height - 1),
                width,
                height);

            if (rooms.Any(existing => existing.Intersects(candidate, padding: 1)))
                continue;

            Carve(map, candidate);
            rooms.Add(candidate);
        }

        // A seed unlucky enough to place nothing still has to be playable.
        if (rooms.Count == 0)
        {
            var fallback = new GridRect(
                Width / 4,
                Height / 4,
                Math.Max(Width / 2, 1),
                Math.Max(Height / 2, 1));

            Carve(map, fallback);
            rooms.Add(fallback);
        }

        return rooms;
    }

    /// <summary>
    /// Reorders the rooms so each one is followed by its nearest unvisited
    /// neighbour.
    /// </summary>
    /// <remarks>
    /// Greedy and therefore not the shortest tour, which does not matter: the point
    /// is that consecutive rooms are close, so the corridor between them is short
    /// enough to read as a passage instead of a trench across the map.
    /// </remarks>
    private static List<GridRect> ChainByProximity(List<GridRect> rooms)
    {
        var remaining = new List<GridRect>(rooms);
        var chain = new List<GridRect>(rooms.Count) { remaining[0] };

        remaining.RemoveAt(0);

        while (remaining.Count > 0)
        {
            var from = chain[^1].Center;
            var nearest = 0;
            var nearestDistance = int.MaxValue;

            for (var i = 0; i < remaining.Count; i++)
            {
                var to = remaining[i].Center;
                var dx = to.X - from.X;
                var dy = to.Y - from.Y;
                var distance = dx * dx + dy * dy;

                if (distance >= nearestDistance)
                    continue;

                nearest = i;
                nearestDistance = distance;
            }

            chain.Add(remaining[nearest]);
            remaining.RemoveAt(nearest);
        }

        return chain;
    }

    private void Connect(TileMap map, GridPosition from, GridPosition to, Random random)
    {
        // Which leg comes first is the only variety an L-corridor has, and without
        // it every junction in the dungeon turns the same way.
        if (random.Next(2) == 0)
        {
            CarveHorizontal(map, from.X, to.X, from.Y);
            CarveVertical(map, from.Y, to.Y, to.X);
        }
        else
        {
            CarveVertical(map, from.Y, to.Y, from.X);
            CarveHorizontal(map, from.X, to.X, to.Y);
        }
    }

    private void CarveHorizontal(TileMap map, int fromX, int toX, int y)
    {
        for (var x = Math.Min(fromX, toX); x <= Math.Max(fromX, toX); x++)
        for (var offset = 0; offset < CorridorWidth; offset++)
            SetFloor(map, x, y + offset);
    }

    private void CarveVertical(TileMap map, int fromY, int toY, int x)
    {
        for (var y = Math.Min(fromY, toY); y <= Math.Max(fromY, toY); y++)
        for (var offset = 0; offset < CorridorWidth; offset++)
            SetFloor(map, x + offset, y);
    }

    private static void Carve(TileMap map, GridRect room)
    {
        for (var y = room.Y; y < room.Bottom; y++)
        for (var x = room.X; x < room.Right; x++)
            SetFloor(map, x, y);
    }

    /// Clamped to the inside of the border, so a corridor widened toward the edge
    /// cannot open a hole in the outer wall.
    private static void SetFloor(TileMap map, int x, int y)
    {
        if (x < 1 || y < 1 || x >= map.Width - 1 || y >= map.Height - 1)
            return;

        map[x, y] = MapTiles.Floor;
    }
}
