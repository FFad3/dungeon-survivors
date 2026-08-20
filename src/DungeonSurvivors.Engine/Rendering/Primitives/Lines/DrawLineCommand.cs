using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

public readonly record struct DrawLineCommand(
    Line2D Line,
    float Thickness,
    Color Color) : IRenderCommand
{
    public void Execute(IRenderer renderer)
        => renderer.DrawLine(Line, Thickness, Color);
}
