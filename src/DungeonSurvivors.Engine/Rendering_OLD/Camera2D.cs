using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering;

[StructLayout(LayoutKind.Sequential)]
public record struct Camera2D(Vector2 Position, float Zoom = 1f);