using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Pipeline;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal readonly record struct DrawCircleCommand(Circle2D Circle, Color Color) : IRenderCommand;
