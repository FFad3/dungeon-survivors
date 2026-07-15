using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Rendering_OLD;

[StructLayout(LayoutKind.Sequential)]
public readonly record struct RenderView(Viewport Viewport, Camera2D Camera, RenderLayer RenderLayer);