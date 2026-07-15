using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering_OLD;

[StructLayout(LayoutKind.Sequential)]
public record struct Camera2D(Vector2 Position, float Zoom = 1f);