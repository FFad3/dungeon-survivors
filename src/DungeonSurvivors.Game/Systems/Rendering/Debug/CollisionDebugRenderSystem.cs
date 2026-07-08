using System.Drawing;
using System.Numerics;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Systems.Updates.Collision;

namespace DungeonSurvivors.Game.Systems.Rendering.Debug;

/// <summary>
/// Debug overlay for the collision broad phase. Draws the spatial grid the detector built
/// this frame (one outlined cell per occupied cell, with its body count), a red line for
/// every confirmed contact, and a HUD line showing how much work the grid saved: how many
/// narrow-phase checks ran versus the brute-force n² sweep it replaced.
/// </summary>
/// <remarks>
/// Reads the same <see cref="CollisionBuffer"/> and <see cref="FlatSpatialGrid"/> instances
/// the update pipeline fills, so it never recomputes anything — it just visualises the
/// state left behind after detection and resolution ran this frame.
/// </remarks>
public sealed class CollisionDebugRenderSystem : IRenderSystem
{
    private static readonly Color ColliderColor = Color.Lime;
    private static readonly Color CellColor = Color.FromArgb(160, 90, 150, 255);
    private static readonly Color CountColor = Color.White;
    private static readonly Color ContactColor = Color.Cyan; // stands out on the red bodies
    private static readonly Color HudColor = Color.Yellow;

    private readonly CollisionBuffer _buffer;
    private readonly FlatSpatialGrid _grid;

    public CollisionDebugRenderSystem(CollisionBuffer buffer, FlatSpatialGrid grid)
    {
        _buffer = buffer;
        _grid = grid;
    }

    public void BuildRenderFrame(World world, IFrame frame)
    {
        DrawColliders(frame);
        DrawCells(frame);
        DrawContacts(frame);
        DrawHud(frame);
    }

    /// Each body's collider outline — the actual collision shape, drawn from the same
    /// snapshot the detector used.
    private void DrawColliders(IFrame frame)
    {
        foreach (var body in _buffer.Bodies)
            frame.Add(
                new CircleOutlineRenderItem(body.Position, body.Radius, 1f, ColliderColor),
                RenderLayers.Debug);
    }

    /// One outlined square per occupied cell, with the number of bodies it holds.
    private void DrawCells(IFrame frame)
    {
        foreach (var cell in _grid.OccupiedCells)
        {
            var (x, y, size) = _grid.CellRect(cell);
            var center = new Vector2(x + size * 0.5f, y + size * 0.5f);

            frame.Add(
                new RectangleOutlineRenderItem(center, new Vector2(size, size), 1f, CellColor),
                RenderLayers.Debug);

            var count = _grid.BodiesInCell(cell).Length;
            frame.Add(
                new TextRenderItem(count.ToString(), new Vector2(x + 3f, y + 2f), 12, CountColor),
                RenderLayers.Debug);
        }
    }

    /// A line between the two bodies of every confirmed overlap.
    private void DrawContacts(IFrame frame)
    {
        var bodies = CollectionsMarshal.AsSpan(_buffer.Bodies);
        foreach (var pair in _buffer.Pairs)
            frame.Add(
                new LineRenderItem(bodies[pair.A].Position, bodies[pair.B].Position, 2f, ContactColor),
                RenderLayers.Debug);
    }

    /// Readout of the frame's work: bodies, occupied cells, checks vs brute-force, contacts.
    private void DrawHud(IFrame frame)
    {
        var n = _buffer.Bodies.Count;
        if (n == 0)
            return;

        var bruteForce = n * (n - 1) / 2;
        var line1 = $"bodies {n}   cells {_grid.OccupiedCells.Count}   contacts {_buffer.Pairs.Count}";
        var line2 = $"checks {_buffer.Checks}  vs brute-force {bruteForce}";

        var (ox, oy) = _grid.WorldOrigin;
        frame.Add(new TextRenderItem(line1, new Vector2(ox, oy - 42f), 16, HudColor), RenderLayers.Debug);
        frame.Add(new TextRenderItem(line2, new Vector2(ox, oy - 22f), 16, HudColor), RenderLayers.Debug);
    }
}
