using System.Drawing;
using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Pipeline;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

internal readonly record struct DrawSpriteCommand(
    TextureHandle Texture,
    Rectangle2D Source,
    Rectangle2D Destination,
    Color Tint) : IRenderCommand;
