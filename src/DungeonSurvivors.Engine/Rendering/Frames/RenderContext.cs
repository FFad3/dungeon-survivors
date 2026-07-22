using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;

namespace DungeonSurvivors.Engine.Rendering.Frames;

public sealed class RenderContext
{
    private readonly RenderFrame _frame;

    internal RenderContext(RenderFrame frame)
    {
        _frame = frame;
    }

    public void DrawRectangle(in Rectangle2D rectangle, in Color color, int drawOrder = 0)
    {
        foreach (var view in _frame.Views)
        {
            view.Queue.DrawRectangle(rectangle, color, drawOrder);
        }
    }

    public void DrawLine(Line2D line, float lineRendererThickness, Color lineRendererColor, int lineRendererDrawOrder)
    {
        foreach (var view in _frame.Views)
        {
            view.Queue.DrawLine(line, lineRendererThickness, lineRendererColor, lineRendererDrawOrder);
        }
    }

    public void DrawCircle(Circle2D circle, Color circleRendererColor, int circleRendererDrawOrder)
    {
        foreach (var view in _frame.Views)
        {
            view.Queue.DrawCircle(circle, circleRendererColor, circleRendererDrawOrder);
        }
    }

    public void DrawSprite(
        in TextureHandle texture,
        in Rectangle2D source,
        in Rectangle2D destination,
        in Color tint,
        int drawOrder = 0)
    {
        foreach (var view in _frame.Views)
        {
            view.Queue.DrawSprite(texture, source, destination, tint, drawOrder);
        }
    }
}