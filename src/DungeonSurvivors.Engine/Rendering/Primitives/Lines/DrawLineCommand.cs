using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Pipeline;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

internal readonly record struct DrawLineCommand(Line2D Line, float Thickness, Color Color) : IRenderCommand;
