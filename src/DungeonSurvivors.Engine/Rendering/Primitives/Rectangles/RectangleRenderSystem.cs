using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Rectangles;

internal sealed class RectangleRenderSystem : IRenderSystem
{
    public void Execute(GameWorld gameWorld, IRenderQueue commands)
    {
        var writer = commands.GetWriter<DrawRectangleCommand>();
        gameWorld.Query()
            .ForEach<Transform2D, RectangleRenderer>((_, transforms, renderers) =>
            {
                for (int i = 0; i < transforms.Length; i++)
                {
                    ref readonly var transform = ref transforms[i];
                    ref readonly var rectangleRenderer = ref renderers[i];

                    var topLeft = transform.Position - rectangleRenderer.Size * 0.5f;

                    var rectangle = new Rectangle2D(topLeft, rectangleRenderer.Size);

                    writer.Write(
                        new DrawRectangleCommand(rectangle, rectangleRenderer.Color),
                        rectangleRenderer.Layer);
                }
            });
    }
}