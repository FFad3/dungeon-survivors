using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Commands;
using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Rendering.Frames;

internal sealed class RenderFrame
{
    private readonly List<RenderView> _views = [];
    internal ReadOnlySpan<RenderView> Views => CollectionsMarshal.AsSpan(_views);
    public RenderQueue Commands { get; } = new();

    internal void AddView(in Camera2D camera, in Viewport viewport, int order)
    {
        _views.Add(new RenderView(camera, viewport, order));
    }

    public void Prepare()
    {
        _views.Sort();
        Commands.Prepare();
    }

    /// <summary>
    /// Empties the frame for reuse, keeping the allocated buffers.
    /// </summary>
    internal void Reset()
    {
        _views.Clear();
        Commands.Reset();
    }
}