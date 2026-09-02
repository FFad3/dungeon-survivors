using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

/// <summary>
/// Makes a camera entity track another entity's position.
/// </summary>
public struct CameraFollow
{
    /// <summary>Entity to follow. When it dies the camera holds its last position.</summary>
    public Entity Target;

    /// <summary>
    /// How quickly the camera closes the gap, in units of "per second". Zero snaps
    /// to the target; larger is stiffer. Framerate independent.
    /// </summary>
    public float Smoothing;

    public static CameraFollow Of(Entity target, float smoothing = 8f) => new()
    {
        Target = target,
        Smoothing = smoothing,
    };
}
