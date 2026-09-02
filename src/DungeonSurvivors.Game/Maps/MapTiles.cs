using System.Drawing;
using DungeonSurvivors.Engine.Tiles;

namespace DungeonSurvivors.Game.Maps;

/// <summary>
/// The tile vocabulary of the dungeon: which ids exist and what they look like.
/// </summary>
/// <remarks>
/// Two tiles is the whole alphabet for now — you can walk here, or you cannot.
/// Doors, pits and water are more entries in the set and a generator that places
/// them; no system has to learn about them.
///
/// The dark floor is the deliberate half: the characters are bright, so contrast
/// against the ground is what keeps a fight readable once a pack closes in.
/// </remarks>
public static class MapTiles
{
    public const ushort Floor = 0;
    public const ushort Wall = 1;

    public static readonly TileSet Set = new(
        new TileDefinition(
            Solid: false,
            Color: Color.FromArgb(36, 34, 44),
            Alternate: Color.FromArgb(41, 39, 50)),
        new TileDefinition(
            Solid: true,
            Color: Color.FromArgb(74, 72, 88),
            Alternate: Color.FromArgb(66, 64, 80)));
}
