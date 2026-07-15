using System.Numerics;
using DungeonSurvivors.Engine.Worlds.Tiles;

namespace DungeonSurvivors.Game.Tiles;

/// <summary>
/// Prostokątna mapa kafli o stałym rozmiarze komórki.
/// </summary>
/// <remarks>
/// Mapa przechowuje wyłącznie dane kafli i tłumaczy pozycje między
/// przestrzenią kafli a przestrzenią świata. Znaczenie kafla
/// (ściana, podłoga itd.) definiuje gra poprzez typ
/// <typeparamref name="TTile"/>.
/// </remarks>
/// <typeparam name="TTile">
/// Typ pojedynczego kafla, na przykład enum zdefiniowany przez grę.
/// </typeparam>
public sealed class TileMap<TTile>
    where TTile : struct
{
    private readonly TTile[] _tiles;

    public int Width { get; }
    public int Height { get; }
    public float TileSize { get; }

    public TileMap(int width, int height, float tileSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(tileSize);

        Width = width;
        Height = height;
        TileSize = tileSize;

        _tiles = new TTile[width * height];
    }

    public TTile this[GridPosition position]
    {
        get
        {
            EnsureContains(position);
            return _tiles[ToIndex(position)];
        }
        set
        {
            EnsureContains(position);
            _tiles[ToIndex(position)] = value;
        }
    }

    /// <summary>
    /// Określa, czy pozycja mieści się w granicach mapy.
    /// </summary>
    public bool Contains(GridPosition position)
        => position.X >= 0
           && position.X < Width
           && position.Y >= 0
           && position.Y < Height;

    /// <summary>
    /// Ustawia wszystkie kafle mapy na podaną wartość.
    /// </summary>
    public void Fill(TTile tile) => Array.Fill(_tiles, tile);

    /// <summary>
    /// Zwraca kafel zawierający podaną pozycję w przestrzeni świata.
    /// </summary>
    public GridPosition ToGrid(Vector2 worldPosition)
    {
        /*
         * Floor, nie rzutowanie na int — rzutowanie ucina w stronę zera,
         * więc pozycje o ujemnych współrzędnych trafiałyby do kafla 0
         * zamiast do kafla -1.
         */
        return new GridPosition(
            (int)MathF.Floor(worldPosition.X / TileSize),
            (int)MathF.Floor(worldPosition.Y / TileSize));
    }

    /// <summary>
    /// Zwraca lewy górny róg kafla w przestrzeni świata.
    /// </summary>
    public Vector2 ToWorld(GridPosition position)
        => new(position.X * TileSize, position.Y * TileSize);

    /// <summary>
    /// Zwraca środek kafla w przestrzeni świata.
    /// </summary>
    public Vector2 ToWorldCenter(GridPosition position)
        => new(
            (position.X + 0.5f) * TileSize,
            (position.Y + 0.5f) * TileSize);

    private int ToIndex(GridPosition position)
        => position.Y * Width + position.X;

    private void EnsureContains(GridPosition position)
    {
        if (!Contains(position))
        {
            throw new ArgumentOutOfRangeException(
                nameof(position),
                position,
                "Position is outside of the tile map.");
        }
    }
}