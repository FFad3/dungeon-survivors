namespace DungeonSurvivors.Engine.Rendering_OLD;

//TODO: Add support for layering and ordering
public sealed class RenderFrame
{
    private readonly List<RenderView> _views = [];
    private readonly List<RectangleRenderCommand> _rectangles = [];

    public IReadOnlyList<RenderView> Views => _views;
    public IReadOnlyList<RectangleRenderCommand> Rectangles => _rectangles;

    public void SetMainView(RenderView view)
    {
        if (_views.Count == 0)
        {
            _views.Add(view);
        }
        else
        {
            _views[0] = view;
        }
    }

    public void AddView(RenderView view) => _views.Add(view);

    public void AddRectangle(RectangleRenderCommand command)
    {
        _rectangles.Add(command);
    }

    public void Clear()
    {
        _views.Clear();
        _rectangles.Clear();
    }
}