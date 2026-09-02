using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Tiles;

/// <summary>
/// Draws the tile map underneath everything else, one command per visible cell.
/// </summary>
/// <remarks>
/// Culled against <see cref="CameraBounds"/>: a dungeon is thousands of cells and
/// a screen holds a few hundred, so drawing the whole map would spend most of the
/// frame on geometry behind the viewer. With no camera reporting bounds it falls
/// back to drawing everything, which is wrong only in cost.
///
/// Commands go through <see cref="IRenderQueue.Enqueue"/> rather than a writer,
/// because a writer pins everything to layer 0 and the floor has to come out
/// under the characters standing on it.
/// </remarks>
public sealed class TileMapRenderSystem : IRenderSystem
{
    /// One cell of margin, so a tile straddling the screen edge is still drawn.
    private const int Margin = 1;

    private readonly int _layer;

    public TileMapRenderSystem(int layer = -100)
    {
        _layer = layer;
    }

    public void Execute(World world, IRenderQueue commands)
    {
        if (!TileMapRef.TryFind(world, out var map))
            return;

        var visible = CameraBounds.TryUnion(world, out var union)
            ? union
            : map.Bounds;

        var min = map.ToGrid(new System.Numerics.Vector2(visible.X, visible.Y));
        var max = map.ToGrid(new System.Numerics.Vector2(
            visible.X + visible.Width,
            visible.Y + visible.Height));

        var fromX = Math.Max(min.X - Margin, 0);
        var fromY = Math.Max(min.Y - Margin, 0);
        var toX = Math.Min(max.X + Margin, map.Width - 1);
        var toY = Math.Min(max.Y + Margin, map.Height - 1);

        for (var y = fromY; y <= toY; y++)
        for (var x = fromX; x <= toX; x++)
        {
            ref readonly var definition = ref map.TileSet[map[x, y]];
            var destination = map.CellBounds(x, y);

            if (definition.Sprite is { } sprite)
            {
                commands.Enqueue(
                    new DrawSpriteCommand(
                        sprite.Texture,
                        sprite.Source,
                        destination,
                        definition.ColorAt(x, y)),
                    _layer);

                continue;
            }

            commands.Enqueue(
                new DrawRectangleCommand(destination, definition.ColorAt(x, y)),
                _layer);
        }
    }
}
