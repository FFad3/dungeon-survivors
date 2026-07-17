using System.Drawing;
using DungeonSurvivors.Engine.Geometry;

namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderQueue
{
    void DrawRectangle(in Rectangle2D rectangle, in Color color, int drawOrder = 0);
}