using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Cameras;

namespace DungeonSurvivors.Engine.Rendering;

public interface IFrame
{
    Camera2D Camera { get; set; }
    ReadOnlySpan<RenderItem> Items();
    void Add(RenderItem item);
}

public sealed class RenderFrame : IFrame
{
    private readonly List<RenderItem> _items = new();
    public Camera2D Camera { get; set; }

    public ReadOnlySpan<RenderItem> Items() => CollectionsMarshal.AsSpan(_items);

    public void Add(RenderItem item)
    {
        _items.Add(item);
    }

    public void Clear()
    {
        _items.Clear();
        Camera = default;
    }

    public void SortByLayer()
    {
        _items.Sort(static (a, b) => a.Layer.CompareTo(b.Layer));
    }
}