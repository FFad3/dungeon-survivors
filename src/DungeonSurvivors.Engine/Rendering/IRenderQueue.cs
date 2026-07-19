using System.Drawing;
using DungeonSurvivors.Engine.Geometry;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderQueue
{
    void DrawRectangle(in Rectangle2D rectangle, in Color color, int drawOrder = 0);

    void DrawCircle(in Circle2D circle, in Color color, int drawOrder = 0);

    void DrawLine(in Line2D line, float thickness, in Color color, int drawOrder = 0);
}