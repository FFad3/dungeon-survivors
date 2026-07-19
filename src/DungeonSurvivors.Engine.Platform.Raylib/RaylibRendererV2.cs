using DungeonSurvivors.Engine.Geometry;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Views;
using Camera2D = DungeonSurvivors.Engine.Rendering.Cameras.Camera2D;
using Color = System.Drawing.Color;
using Rectangle = Raylib_cs.Rectangle;

namespace DungeonSurvivors.Engine.Platform.Raylib;

public sealed class RaylibRendererV2 : IRenderer
{
    private Viewport _viewport;
    private bool _viewportActive;
    private bool _cameraActive;
    
    public void BeginFrame() => Raylib_cs.Raylib.BeginDrawing();
    public void Clear(Color color) => Raylib_cs.Raylib.ClearBackground(ToNativeColor(color));

    public void SetViewport(in Viewport viewport)
    {
        if (_cameraActive)
            throw new InvalidOperationException("The viewport cannot be changed while a camera is active.");

        if (_viewportActive)
            Raylib_cs.Raylib.EndScissorMode();

        _viewport = viewport;
        _viewportActive = true;
        Raylib_cs.Raylib.BeginScissorMode(
            viewport.X,
            viewport.Y,
            viewport.Width,
            viewport.Height);
    }

    public void BeginCamera(in Camera2D camera)
    {
        if (!_viewportActive)
            throw new InvalidOperationException("A viewport must be set before starting a camera.");

        if (_cameraActive)
            throw new InvalidOperationException("A camera is already active.");

        var nativeCamera = new Raylib_cs.Camera2D(
            offset: camera.Offset,
            target: camera.Target,
            rotation: camera.Rotation,
            zoom: camera.Zoom);

        Raylib_cs.Raylib.BeginMode2D(nativeCamera);

        _cameraActive = true;
    }

    public void EndCamera()
    {
        if (!_cameraActive) throw new InvalidOperationException("No camera is currently active.");
        Raylib_cs.Raylib.EndMode2D();
        _cameraActive = false;
    }

    public void EndFrame()
    {
        if (_cameraActive)
            throw new InvalidOperationException("The camera must be ended before ending the frame.");
        Raylib_cs.Raylib.EndDrawing();
    }

    public void DrawFrameRate(int x, int y) => Raylib_cs.Raylib.DrawFPS(x, y);
    public void DrawRectangle(in Rectangle2D rectangle, in Color color)
    {
        var nativeRectangle = new Rectangle(
            rectangle.X,
            rectangle.Y,
            rectangle.Width,
            rectangle.Height);

        Raylib_cs.Raylib.DrawRectangleRec(nativeRectangle, ToNativeColor(color));
    }
    
    public void DrawRectangleLines(in Rectangle2D rectangle,float thickness, in Color color)
    {
        var nativeRectangle = new Rectangle(
            rectangle.X,
            rectangle.Y,
            rectangle.Width,
            rectangle.Height);

        Raylib_cs.Raylib.DrawRectangleLinesEx(nativeRectangle, thickness, ToNativeColor(color));
    }

    public void DrawCircle(in Circle2D circle, in Color color)
        => Raylib_cs.Raylib.DrawCircleV(circle.Center, circle.Radius, ToNativeColor(color));

    public void DrawLine(in Line2D line, float thickness, in Color color)
        => Raylib_cs.Raylib.DrawLineEx(line.Start, line.End, thickness, ToNativeColor(color));

    private static Raylib_cs.Color ToNativeColor(in Color color)
        => new(
            color.R,
            color.G,
            color.B,
            color.A);
}