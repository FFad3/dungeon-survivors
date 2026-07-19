using System.Drawing;
using DungeonSurvivors.Engine.Geometry;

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
}