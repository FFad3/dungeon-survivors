using System.Drawing;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Tiles;

/// <summary>
/// What one tile id means: whether it blocks movement and how it is drawn.
/// </summary>
/// <remarks>
/// The map itself stores nothing but ids, so this is the only place that knows a
/// wall is solid. Collision and rendering both read it, which is what keeps the
/// two from drifting apart — a tile cannot look like a wall and be walked through.
///
/// <see cref="Sprite"/> is optional. Until there is tile art the renderer falls
/// back to a flat colour, and dropping a sprite in later changes the look without
/// touching a system.
/// </remarks>
public readonly record struct TileDefinition(
    bool Solid,
    Color Color,
    Color? Alternate = null,
    Sprite? Sprite = null)
{
    /// <summary>
    /// Colour for one cell, alternating on grid parity.
    /// </summary>
    /// <remarks>
    /// A single flat colour makes a large floor look like nothing is happening
    /// when you walk across it. The checker gives the eye something to measure
    /// movement against, which is worth more here than it sounds.
    /// </remarks>
    public Color ColorAt(int x, int y)
        => ((x + y) & 1) == 0 ? Color : Alternate ?? Color;
}

/// <summary>
/// The tile vocabulary of a map: definition per id, indexed by the id itself.
/// </summary>
public sealed class TileSet
{
    private readonly TileDefinition[] _definitions;

    public TileSet(params TileDefinition[] definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);

        if (definitions.Length == 0)
            throw new ArgumentException("A tile set needs at least one definition.", nameof(definitions));

        _definitions = definitions;
    }

    public int Count => _definitions.Length;

    public ref readonly TileDefinition this[ushort tile] => ref _definitions[tile];
}
