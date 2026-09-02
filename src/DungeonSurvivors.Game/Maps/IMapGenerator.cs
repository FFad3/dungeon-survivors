using DungeonSurvivors.Engine.Tiles;

namespace DungeonSurvivors.Game.Maps;

/// <summary>
/// Builds the map a run is played in.
/// </summary>
/// <remarks>
/// The seam exists so the layout can be swapped without touching anything that
/// reads a map: a hand-authored room loaded from ASCII, a Tiled export, or the
/// procedural one below all produce the same <see cref="TileMap"/>, and collision
/// and rendering cannot tell which was used.
///
/// Generation is a pure function of the seed. Same seed, same dungeon — which is
/// what makes a bad layout reportable instead of a story about one you once saw.
/// </remarks>
public interface IMapGenerator
{
    GeneratedMap Generate(int seed);
}

/// <summary>
/// A generated map, plus the little the caller needs to populate it: where the
/// player starts, and the rooms it can put things in.
/// </summary>
/// <remarks>
/// Spawning wants rooms rather than a scan for open floor — a corridor is open
/// floor too, and a pack that spawns in one is a queue, not a fight.
/// </remarks>
public readonly record struct GeneratedMap(
    TileMap Map,
    IReadOnlyList<GridRect> Rooms,
    GridPosition Start);

/// <summary>An axis-aligned block of cells. Right and Bottom are exclusive.</summary>
public readonly record struct GridRect(int X, int Y, int Width, int Height)
{
    public int Right => X + Width;

    public int Bottom => Y + Height;

    public GridPosition Center => new(X + Width / 2, Y + Height / 2);

    public bool Contains(int x, int y)
        => x >= X && x < Right && y >= Y && y < Bottom;

    /// <summary>
    /// Overlap test with a gap: <paramref name="padding"/> cells of clearance
    /// count as touching, which is what keeps two rooms from merging into one
    /// L-shaped cavern with no wall between them.
    /// </summary>
    public bool Intersects(GridRect other, int padding = 0)
        => X - padding < other.Right
           && Right + padding > other.X
           && Y - padding < other.Bottom
           && Bottom + padding > other.Y;
}
