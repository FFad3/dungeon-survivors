using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

public readonly record struct DrawRectangleCommand(Rectangle2D Rectangle, Color Color) : IRenderCommand
{
    public void Execute(IRenderer renderer)
    {
        renderer.DrawRectangle(Rectangle, Color);
    }
}
