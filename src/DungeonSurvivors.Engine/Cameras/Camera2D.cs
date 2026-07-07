using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Cameras;

[StructLayout(LayoutKind.Sequential)]
public record struct Camera2D(Vector2 Offset, Vector2 Target, float Rotation, float Zoom)
{
    /// <summary>
    /// Camera offset (displacement from target)
    /// </summary>
    public Vector2 Offset = Offset;

    /// <summary>
    /// Camera target (rotation and zoom origin)
    /// </summary>
    public Vector2 Target = Target;

    /// <summary>
    ///  Camera rotation in degrees
    /// </summary>
    public float Rotation = Rotation;

    /// <summary>
    /// Camera zoom (scaling), should be 1.0f by default
    /// </summary>
    public float Zoom = Zoom;
}