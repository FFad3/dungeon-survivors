using System.Drawing;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Rendering.Debug;

/// <summary>
/// Debug: Draws center of transforms
/// </summary>
public sealed class TransformRenderSystem : IRenderSystem
{
    private static readonly Color Color = Color.Yellow;
    private static readonly float Radius = 1f;

    public void BuildRenderFrame(World world, IFrame frame)
    {
        world.ForEach<Transform2D, Collider2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);

            frame.Add(
                new CircleFilledRenderItem(
                    transform.Position,
                    Radius,
                    Color
                ),
                RenderLayers.Debug
            );
        });
    }
}

/// <summary>
/// Debug: Draws DirectionVector
/// </summary>
public sealed class VelocityRenderSystem : IRenderSystem
{
    private static readonly Color Color = Color.Orange;
    private static readonly float Thickness = 1f;

    public void BuildRenderFrame(World world, IFrame frame)
    {
        world.ForEach<Transform2D, Velocity2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var velocity = ref world.Get<Velocity2D>(entity);

            frame.Add(
                new LineRenderItem(
                    transform.Position,
                    transform.Position + velocity.Value,
                    Thickness,
                    Color
                ),
                RenderLayers.Debug
            );
        });
    }
}