using System.Drawing;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Commands;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

public readonly record struct DrawSpriteCommand(
    TextureHandle Texture,
    Rectangle2D Source,
    Rectangle2D Destination,
    Color Tint,
    bool FlipX = false) : IRenderCommand
{
    public void Execute(IRenderer renderer)
    {
        renderer.DrawSprite(Texture, Source, Destination, Tint, FlipX);
    }
}
