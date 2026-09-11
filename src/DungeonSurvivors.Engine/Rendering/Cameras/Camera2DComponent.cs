using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

public struct Camera2DComponent : IComponent
{
    public float Zoom = 1.0f;

    public Camera2DComponent()
    {
    }

    public static Camera2DComponent Default => new()
    {
        Zoom = 1.0f
    };
}