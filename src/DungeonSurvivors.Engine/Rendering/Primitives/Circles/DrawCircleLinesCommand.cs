using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

public readonly record struct DrawCircleLinesCommand(
    Circle2D Circle,
    Color Color) : IRenderCommand
{
    public void Execute(IRenderer renderer)
        => renderer.DrawCircleLines(Circle, Color);
}
