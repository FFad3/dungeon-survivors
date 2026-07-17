using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Pipeline;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal readonly record struct DrawRectangleCommand(Rectangle2D Rectangle, Color Color) : IRenderCommand;