using DungeonSurvivors.Engine.Cameras;
using DungeonSurvivors.Engine.Rendering.RenderItems;

namespace DungeonSurvivors.Engine.Rendering;

public interface IFrame
{
    Camera2D Camera { get; set; }
    ReadOnlySpan<RenderCommandRef> Order { get; }
    void Add<T>(T item, int layer) where T : struct, IRenderItem;
    ref readonly T Get<T>(in RenderCommandRef commandRef) where T : struct, IRenderItem;
}

public sealed class RenderFrame : IFrame
{
    private readonly RenderQueue _renderQueue = new();

    public Camera2D Camera { get; set; }

    public ReadOnlySpan<RenderCommandRef> Order => _renderQueue.OrderSpan;

    public void Add<T>(T item, int layer)
        where T : struct, IRenderItem
    {
        _renderQueue.Add(item, layer);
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