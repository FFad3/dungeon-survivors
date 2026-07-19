using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Frames;

internal sealed class RenderFrame
{
    private readonly List<RenderView> _views = [];
    internal ReadOnlySpan<RenderView> Views => CollectionsMarshal.AsSpan(_views);

    internal void AddView(in RenderViewDescription description)
    {
        var view = new RenderView(description);
        _views.Add(view);
    }

    public void Prepare()
    {
        _views.Sort();

        foreach (var view in _views)
            view.Prepare();
    }
}