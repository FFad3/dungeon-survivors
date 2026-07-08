using System.Drawing;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game.Systems.Rendering.Debug;

/// <summary>
/// Debug gizmo: draws each entity's Collider2D as a coloured outline so the
/// actual collision shape is visible on top of the sprite.
/// </summary>
public sealed class ColliderRenderSystem : IRenderSystem
{
    private static readonly Color GizmoColor = Color.Lime;

    public void BuildRenderFrame(World world, IFrame frame)
    {
        world.ForEach<Transform2D, Collider2D>(entity =>
        {
            ref var transform = ref world.Get<Transform2D>(entity);
            ref var collider = ref world.Get<Collider2D>(entity);

            frame.Add(
                new CircleOutlineRenderItem(
                    transform.Position,
                    collider.Radius,
                    1f,
                    GizmoColor
                ),
                RenderLayers.Debug
            );
        });
    }
}