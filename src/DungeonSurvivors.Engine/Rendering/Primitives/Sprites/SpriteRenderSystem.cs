using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Sprites;

internal sealed class SpriteRenderSystem : IRenderSystem
{
    public void Execute(GameWorld gameWorld, IRenderQueue commands)
    {
        gameWorld.Query().ForEach<Transform2D, SpriteRenderer>((_, transforms, renderers) =>
        {
            for (int i = 0; i < transforms.Length; i++)
            {
                ref readonly var transform = ref transforms[i];
                ref readonly var spriteRenderer = ref renderers[i];

                // Centre the sprite on the transform, matching RectangleRenderSystem.
                var topLeft = transform.Position - spriteRenderer.Size * 0.5f;
                var destination = new Rectangle2D(topLeft, spriteRenderer.Size);

                commands.Enqueue(
                    new DrawSpriteCommand(
                        spriteRenderer.Sprite.Texture,
                        spriteRenderer.Sprite.Source,
                        destination,
                        spriteRenderer.Tint),
                    spriteRenderer.Layer);
            }
        });
    }
}