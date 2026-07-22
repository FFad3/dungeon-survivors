using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Sprites;

internal sealed class SpriteRenderSystem : IRenderSystem
{
    public void Execute(IWorldContext worldContext, RenderContext context)
    {
        foreach (var entity in worldContext.Ecs.Queries.With<Transform2D, SpriteRenderer>())
        {
            ref readonly var transform = ref worldContext.Ecs.Components.Get<Transform2D>(entity);
            ref readonly var spriteRenderer = ref worldContext.Ecs.Components.Get<SpriteRenderer>(entity);

            // Centre the sprite on the transform, matching RectangleRenderSystem.
            var topLeft = transform.Position - spriteRenderer.Size * 0.5f;
            var destination = new Rectangle2D(topLeft, spriteRenderer.Size);

            context.DrawSprite(
                spriteRenderer.Sprite.Texture,
                spriteRenderer.Sprite.Source,
                destination,
                spriteRenderer.Tint,
                spriteRenderer.Layer);
        }
    }
}
