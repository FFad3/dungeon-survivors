using DungeonSurvivors.Engine.Rendering.Primitives.Circles;
using DungeonSurvivors.Engine.Rendering.Primitives.Lines;
using DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;
using DungeonSurvivors.Engine.Rendering.Sprites;

namespace DungeonSurvivors.Engine.Rendering;

internal static class BuiltInRenderSystems
{
    public static void AddTo(RenderPipelineBuilder builder)
    {
        builder
            .Add(new RectangleRenderSystem())
            .Add(new SpriteRenderSystem());
        // .Add(new CircleRenderSystem())
        // .Add(new LineRenderSystem())
    }
}