using DungeonSurvivors.Game.Tiles;

namespace DungeonSurvivors.Engine.Worlds.Tiles;

/// <summary>
/// Pozycja w dyskretnej przestrzeni kafli.
/// </summary>
/// <remarks>
/// Struktura jest czystą współrzędną — nie zna rozmiaru kafla
/// ani przestrzeni świata. Tłumaczeniem między przestrzenią kafli
/// a przestrzenią świata zajmuje się <see cref="TileMap{TTile}"/>.
/// </remarks>
public readonly record struct GridPosition(int X, int Y)
{
    public static GridPosition operator +(GridPosition left, GridPosition right)
        => new(left.X + right.X, left.Y + right.Y);

    public static GridPosition operator -(GridPosition left, GridPosition right)
        => new(left.X - right.X, left.Y - right.Y);
}
