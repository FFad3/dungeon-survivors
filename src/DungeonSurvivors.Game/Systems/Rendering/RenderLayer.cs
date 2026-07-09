using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;

namespace DungeonSurvivors.Game.Systems.Rendering;

/// <summary>
/// The game's draw bands, back-to-front: the enum value IS the draw order, so a
/// higher member always draws over a lower one. Insert a band by adding a member
/// in the right spot — no magic numbers, no gaps to babysit. Screen-space bands
/// must stay at the top so they render as one contiguous run above the world
/// (the renderer does a single World→Screen camera switch).
/// </summary>
public enum RenderLayer : byte
{
    Background,
    Ground,
    Shadows,
    Props,
    Entities,
    Projectiles,
    Effects,
    Debug,
    Hud,
}

/// <summary>How items inside one layer are ordered relative to each other.</summary>
public enum SortMode : byte
{
    /// Keep the order items were added in. For bands where overlap doesn't matter.
    ByInsertion,

    /// Order by depth (world Y of the feet): lower on screen draws on top.
    ByDepth,
}

/// <summary>
/// Per-layer rendering policy. This is the extension point: new per-layer
/// behaviour (blend mode, render target, parallax factor) becomes a new field
/// here, without touching a single call site.
/// </summary>
public readonly record struct LayerDescriptor(RenderSpace Space, SortMode Sort);

/// <summary>Single source of truth mapping each <see cref="RenderLayer"/> to how
/// the renderer should treat it. Keyed by layer, so row order is irrelevant — add
/// an entry wherever; a missing one is caught at startup, not silently mis-mapped.</summary>
public static class RenderLayerTable
{
    private static readonly Dictionary<RenderLayer, LayerDescriptor> Table = new()
    {
        [RenderLayer.Background]  = new(RenderSpace.World,  SortMode.ByInsertion),
        [RenderLayer.Ground]      = new(RenderSpace.World,  SortMode.ByInsertion),
        [RenderLayer.Shadows]     = new(RenderSpace.World,  SortMode.ByDepth),
        [RenderLayer.Props]       = new(RenderSpace.World,  SortMode.ByDepth),
        [RenderLayer.Entities]    = new(RenderSpace.World,  SortMode.ByDepth),
        [RenderLayer.Projectiles] = new(RenderSpace.World,  SortMode.ByInsertion),
        [RenderLayer.Effects]     = new(RenderSpace.World,  SortMode.ByInsertion),
        [RenderLayer.Debug]       = new(RenderSpace.World,  SortMode.ByInsertion),
        [RenderLayer.Hud]         = new(RenderSpace.Screen, SortMode.ByInsertion),
    };

    // Fail loudly at startup if a layer was added to the enum but not the table,
    // instead of throwing later the first time something draws on that layer.
    static RenderLayerTable()
    {
        foreach (var layer in Enum.GetValues<RenderLayer>())
            if (!Table.ContainsKey(layer))
                throw new InvalidOperationException(
                    $"RenderLayerTable is missing a descriptor for RenderLayer.{layer}.");
    }

    public static LayerDescriptor Describe(RenderLayer layer) =>
        Table.TryGetValue(layer, out var descriptor)
            ? descriptor
            : throw new ArgumentOutOfRangeException(
                nameof(layer), layer, "No descriptor registered for this render layer.");
}

/// <summary>
/// Ergonomic bridge from the game's typed layers to the engine's raw draw queue.
/// Systems call <c>frame.Add(item, RenderLayer.Entities, depth: y)</c>; this looks
/// up the layer's policy and forwards its space plus the (policy-gated) depth to
/// the engine. Depth is ignored for non-<see cref="SortMode.ByDepth"/> layers, so
/// a stray depth on a HUD draw can't accidentally reorder it.
/// </summary>
public static class FrameLayerExtensions
{
    public static void Add<T>(this IFrame frame, T item, RenderLayer layer, float depth = 0f)
        where T : struct, IRenderItem
    {
        var descriptor = RenderLayerTable.Describe(layer);
        var effectiveDepth = descriptor.Sort == SortMode.ByDepth ? depth : 0f;

        frame.Add(item, (int)layer, effectiveDepth, descriptor.Space);
    }
}
