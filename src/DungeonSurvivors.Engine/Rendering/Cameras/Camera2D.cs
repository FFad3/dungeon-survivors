using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Camera2D(Vector2 Offset, Vector2 Target, float Rotation, float Zoom);