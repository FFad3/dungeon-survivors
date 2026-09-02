using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Tiles;

namespace DungeonSurvivors.Engine.Tests;

/// <summary>
/// Covers <see cref="TileMap"/>: the grid-to-world translation everything else
/// builds on, and the border rule the collision pass depends on.
/// </summary>
internal static class TileMapTests
{
    internal static readonly TileSet TwoTiles = new(
        new TileDefinition(Solid: false, Color: Color.Black),
        new TileDefinition(Solid: true, Color: Color.Gray));

    internal const ushort Floor = 0;
    internal const ushort Wall = 1;

    public static void EveryCellRoundTripsThroughWorldSpace()
    {
        var map = TileMap.Centered(9, 7, 32f, TwoTiles);

        for (var y = 0; y < map.Height; y++)
        for (var x = 0; x < map.Width; x++)
        {
            var cell = new GridPosition(x, y);

            Check.Equal(cell, map.ToGrid(map.ToWorldCenter(cell)));
        }
    }

    /// A cast truncates toward zero, which would fold the cells left of the origin
    /// onto the ones right of it. A centred map has half its cells there.
    public static void NegativeWorldPositionsFloorRatherThanTruncate()
    {
        var map = TileMap.Centered(4, 4, 10f, TwoTiles);

        // Origin is (-20, -20), so the world origin sits on the corner between
        // cells 1 and 2 on both axes.
        Check.Equal(new GridPosition(1, 1), map.ToGrid(new Vector2(-0.001f, -0.001f)));
        Check.Equal(new GridPosition(2, 2), map.ToGrid(new Vector2(0.001f, 0.001f)));
    }

    public static void CellsTileTheMapWithoutGaps()
    {
        var map = TileMap.Centered(5, 5, 16f, TwoTiles);

        var first = map.CellBounds(0, 0);
        var next = map.CellBounds(1, 0);

        Check.Approximately(first.X + first.Width, next.X);
        Check.Approximately(map.Bounds.X, first.X);
        Check.Approximately(map.Bounds.X + map.Bounds.Width, map.CellBounds(4, 0).X + 16f);
    }

    /// Outside the map is solid: there is nothing out there to stand on, and the
    /// collision pass leans on it to treat the border as a wall.
    public static void OutsideTheMapIsSolid()
    {
        var map = TileMap.Centered(3, 3, 8f, TwoTiles);
        map.Fill(Floor);

        Check.False(map.IsSolid(1, 1));
        Check.True(map.IsSolid(-1, 1));
        Check.True(map.IsSolid(3, 1));
        Check.True(map.IsSolid(1, -1));
        Check.True(map.IsSolid(1, 3));
    }

    public static void SolidityComesFromTheTileSet()
    {
        var map = TileMap.Centered(3, 3, 8f, TwoTiles);
        map.Fill(Floor);

        Check.False(map.IsSolid(2, 2));

        map[2, 2] = Wall;

        Check.True(map.IsSolid(2, 2));
    }

    public static void ReadingOutsideTheMapThrows()
    {
        var map = TileMap.Centered(3, 3, 8f, TwoTiles);

        Check.Throws<ArgumentOutOfRangeException>(() => _ = map[3, 0]);
        Check.Throws<ArgumentOutOfRangeException>(() => map[0, -1] = Wall);
    }

    public static void FillReplacesEveryCell()
    {
        var map = TileMap.Centered(4, 3, 8f, TwoTiles);
        map[2, 1] = Floor;
        map.Fill(Wall);

        for (var y = 0; y < map.Height; y++)
        for (var x = 0; x < map.Width; x++)
            Check.Equal(Wall, map[x, y]);
    }
}
