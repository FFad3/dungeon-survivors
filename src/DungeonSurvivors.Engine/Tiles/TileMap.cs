using System.Numerics;
using DungeonSurvivors.Engine.Geometry;

namespace DungeonSurvivors.Engine.Tiles;

/// <summary>
/// A rectangular grid of tile ids and the translation between grid space and
/// world space.
/// </summary>
/// <remarks>
/// Plain data on purpose: no entities, no components, one flat array. A dungeon
/// floor is thousands of cells that never move and never differ from their
/// neighbours in anything but an id — giving each one an entity would put the
/// whole map through the broad phase and the render query every frame to
/// discover that nothing changed.
///
/// What a tile *means* lives in <see cref="TileSet"/>. The map only knows ids.
/// </remarks>
public sealed class TileMap
{
    private readonly ushort[] _tiles;

    public TileMap(int width, int height, float tileSize, TileSet tileSet, Vector2 origin)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tileSize);
        ArgumentNullException.ThrowIfNull(tileSet);

        Width = width;
        Height = height;
        TileSize = tileSize;
        TileSet = tileSet;
        Origin = origin;

        _tiles = new ushort[width * height];
    }

    /// <summary>
    /// A map centred on the world origin, which is where a camera with no target
    /// starts and where every demo scene has put the player so far.
    /// </summary>
    public static TileMap Centered(int width, int height, float tileSize, TileSet tileSet)
        => new(width, height, tileSize, tileSet,
            new Vector2(width, height) * tileSize * -0.5f);

    public int Width { get; }

    public int Height { get; }

    /// <summary>Edge length of one cell in world units. Cells are square.</summary>
    public float TileSize { get; }

    /// <summary>World position of the top-left corner of cell (0, 0).</summary>
    public Vector2 Origin { get; }

    public TileSet TileSet { get; }

    public ushort this[int x, int y]
    {
        get
        {
            EnsureContains(x, y);
            return _tiles[y * Width + x];
        }
        set
        {
            EnsureContains(x, y);
            _tiles[y * Width + x] = value;
        }
    }

    public ushort this[GridPosition position]
    {
        get => this[position.X, position.Y];
        set => this[position.X, position.Y] = value;
    }

    public bool Contains(int x, int y)
        => x >= 0 && x < Width && y >= 0 && y < Height;

    public bool Contains(GridPosition position)
        => Contains(position.X, position.Y);

    /// <summary>
    /// Whether a cell blocks movement.
    /// </summary>
    /// <remarks>
    /// Everything outside the map counts as solid. There is nothing out there to
    /// stand on, and answering "solid" rather than throwing is what lets the
    /// collision pass treat the map border like any other wall instead of
    /// carrying a special case for it.
    /// </remarks>
    public bool IsSolid(int x, int y)
        => !Contains(x, y) || TileSet[_tiles[y * Width + x]].Solid;

    public bool IsSolid(GridPosition position) => IsSolid(position.X, position.Y);

    public void Fill(ushort tile) => Array.Fill(_tiles, tile);

    /// <summary>
    /// The cell containing a world position.
    /// </summary>
    public GridPosition ToGrid(Vector2 worldPosition)
    {
        /*
         * Floor, not a cast: a cast truncates toward zero, so anything left of or
         * above the origin would land in cell 0 instead of cell -1.
         */
        var local = worldPosition - Origin;

        return new GridPosition(
            (int)MathF.Floor(local.X / TileSize),
            (int)MathF.Floor(local.Y / TileSize));
    }

    /// <summary>Top-left corner of a cell, in world space.</summary>
    public Vector2 ToWorld(GridPosition position)
        => Origin + new Vector2(position.X, position.Y) * TileSize;

    /// <summary>Centre of a cell, in world space.</summary>
    public Vector2 ToWorldCenter(GridPosition position)
        => Origin + new Vector2(position.X + 0.5f, position.Y + 0.5f) * TileSize;

    /// <summary>The world-space square a cell occupies.</summary>
    public Rectangle2D CellBounds(int x, int y)
        => new(
            Origin.X + x * TileSize,
            Origin.Y + y * TileSize,
            TileSize,
            TileSize);

    /// <summary>The world-space rectangle the whole map occupies.</summary>
    public Rectangle2D Bounds
        => new(Origin.X, Origin.Y, Width * TileSize, Height * TileSize);

    private void EnsureContains(int x, int y)
    {
        if (!Contains(x, y))
        {
            throw new ArgumentOutOfRangeException(
                nameof(x),
                new GridPosition(x, y),
                "Position is outside of the tile map.");
        }
    }
}
