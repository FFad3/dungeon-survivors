using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct RenderView(Viewport Viewport, Camera2D Camera, RenderLayer RenderLayer);