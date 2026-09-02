using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

internal sealed class SpriteRenderSystem : IRenderSystem
{
    public void Execute(World world, IRenderQueue commands)
    {
        foreach (var entity in world.Query().With<Transform2D>().With<SpriteRenderer>())
        {
            ref readonly var transform = ref entity.Get<Transform2D>();
            ref readonly var spriteRenderer = ref entity.Get<SpriteRenderer>();

            // Centre the sprite on the transform, matching RectangleRenderSystem.
            var topLeft = transform.Position - spriteRenderer.Size * 0.5f;
            var destination = new Rectangle2D(topLeft, spriteRenderer.Size);

            commands.Enqueue(
                new DrawSpriteCommand(
                    spriteRenderer.Sprite.Texture,
                    spriteRenderer.Sprite.Source,
                    destination,
                    spriteRenderer.Tint,
                    spriteRenderer.FlipX),
                spriteRenderer.Layer);
        }
    }
}
