using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Lines;

internal sealed class LineRenderSystem : IRenderSystem
{
    public void Execute(GameWorld gameWorld, IRenderQueue commands)
    {
        gameWorld.Query()
            .ForEach<Transform2D, LineRenderer>((_, transforms, renderers) =>
            {
                for (int i = 0; i < transforms.Length; i++)
                {
                    ref readonly var transform = ref transforms[i];
                    ref readonly var lineRenderer = ref renderers[i];

                    var line = new Line2D(
                        transform.Position + lineRenderer.Start,
                        transform.Position + lineRenderer.End);

                    commands.Enqueue(
                        new DrawLineCommand(line, lineRenderer.Thickness, lineRenderer.Color),
                        lineRenderer.Layer);
                }
            });
    }
}