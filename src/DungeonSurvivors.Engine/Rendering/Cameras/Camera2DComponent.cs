namespace DungeonSurvivors.Engine.Rendering.Cameras;

public struct Camera2DComponent
{
    public float Rotation;
    public float Zoom;
    public int RenderOrder;
    public bool Disabled;

    public static Camera2DComponent Default => new()
    {
        Rotation = 0f,
        Zoom = 1f,
        RenderOrder = 0,
        Disabled = false
    };
}