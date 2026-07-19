using System.Numerics;
using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering.Views;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct Viewport(
    int X,
    int Y,
    int Width,
    int Height)
{
    internal Vector2 Center => new(X + Width * 0.5f, Y + Height * 0.5f);
}