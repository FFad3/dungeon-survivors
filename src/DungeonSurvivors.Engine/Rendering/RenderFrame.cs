using DungeonSurvivors.Engine.Cameras;
using DungeonSurvivors.Engine.Rendering.RenderItems;

namespace DungeonSurvivors.Engine.Rendering;

public interface IFrame
{
    Camera2D Camera { get; set; }
    ReadOnlySpan<RenderCommandRef> Order { get; }

    /// <param name="depth">
    /// Intra-layer ordering (typically world Y of the sprite's feet); higher draws
    /// on top. Leave at 0 for layers where insertion order is enough (UI, debug).
    /// </param>
    /// <param name="space">
    /// World (transformed by the camera) or Screen (drawn straight to the frame).
    /// </param>
    void Add<T>(T item, int layer, float depth = 0f, RenderSpace space = RenderSpace.World)
        where T : struct, IRenderItem;
    ref readonly T Get<T>(in RenderCommandRef commandRef) where T : struct, IRenderItem;
}

public sealed class RenderFrame : IFrame
{
    private readonly RenderQueue _renderQueue = new();

    public Camera2D Camera { get; set; }

    public ReadOnlySpan<RenderCommandRef> Order => _renderQueue.OrderSpan;

    public void Add<T>(T item, int layer, float depth = 0f, RenderSpace space = RenderSpace.World)
        where T : struct, IRenderItem
    {
        _renderQueue.Add(item, layer, depth, space);
    }

    public ref readonly T Get<T>(in RenderCommandRef commandRef) where T : struct, IRenderItem =>
        ref _renderQueue.Get<T>(commandRef);

    public void FinalizeForRendering()
    {
        _renderQueue.FinalizeForRendering();
    }

    public void Clear()
    {
        _renderQueue.Clear();
        Camera = default;
    }
}