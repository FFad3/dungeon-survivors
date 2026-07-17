using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Camera2D(Vector2 Offset, Vector2 Target, float Rotation, float Zoom)
{
    /// <summary>
    /// Camera offset (displacement from target)
    /// </summary>
    public readonly Vector2 Offset = Offset;

    /// <summary>
    /// Camera target (rotation and zoom origin)
    /// </summary>
    public readonly Vector2 Target = Target;

    /// <summary>
    ///  Camera rotation in degrees
    /// </summary>
    public readonly float Rotation = Rotation;

    /// <summary>
    /// Camera zoom (scaling), should be 1.0f by default
    /// </summary>
    public readonly float Zoom = Zoom;
}