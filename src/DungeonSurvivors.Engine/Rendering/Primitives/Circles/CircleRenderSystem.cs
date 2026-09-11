using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Rendering.Primitives.Circles;

internal sealed class CircleRenderSystem : IRenderSystem
{
    public void Execute(GameWorld gameWorld, IRenderQueue commands)
    {
        var writer = commands.GetWriter<DrawCircleCommand>();
        gameWorld.Query()
            .ForEach<Transform2D, CircleRenderer>((_, transforms, renderers) =>
            {
                for (int i = 0; i < transforms.Length; i++)
                {
                    ref readonly var transform = ref transforms[i];
                    ref readonly var circleRenderer = ref renderers[i];

                    var circle = new Circle2D(transform.Position, circleRenderer.Radius);
                    writer.Write(new DrawCircleCommand(circle, circleRenderer.Color), circleRenderer.Layer);
                }
            });
    }
}