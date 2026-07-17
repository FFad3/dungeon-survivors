using System.Numerics;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;
using Camera2D = DungeonSurvivors.Engine.Rendering.Cameras.Camera2D;
using Color = System.Drawing.Color;
using IRenderer = DungeonSurvivors.Engine.Rendering_OLD.IRenderer;

namespace DungeonSurvivors.Engine.Platform.Raylib;

[Obsolete]
public sealed class RaylibRenderer : IRenderer
{
    private bool _isInitialized;
    private Viewport _currentViewport;
    private IWindow _window = null!;

    public void Initialize(IWindow window)
    {
        if (_isInitialized)
            throw new InvalidOperationException("Renderer has already been initialized.");

        if (!Raylib_cs.Raylib.IsWindowReady())
            throw new InvalidOperationException("Raylib window must be created before renderer initialization.");

        _window = window;
        _isInitialized = true;
    }

    public void BeginFrame() => Raylib_cs.Raylib.BeginDrawing();
    
    public void BeginViewport(Viewport viewport)
    {
        _currentViewport = viewport;
        Raylib_cs.Raylib.BeginScissorMode(
            viewport.X,
            viewport.Y,
            viewport.Width,
            viewport.Height);
    }

    public void BeginCamera(Camera2D camera) => Raylib_cs.Raylib.BeginMode2D(ToNativeCamera(camera));
    public void EndCamera() =>Raylib_cs.Raylib.EndMode2D();
    public void EndViewport() =>Raylib_cs.Raylib.EndScissorMode();
    public void EndFrame() =>Raylib_cs.Raylib.EndDrawing();
    public void Shutdown()
    {
        /*
         * RaylibWindow odpowiada za CloseWindow().
         * Renderer nie jest właścicielem okna ani kontekstu.
         */
        _isInitialized = false;
    }
    
    public void Clear(Color color) =>Raylib_cs.Raylib.ClearBackground(ToNativeColor(color));

    public void DrawRectangle()
    {
        Raylib_cs.Raylib.DrawCircleV(
            new Vector2(0, 0),
            15f,
            ToNativeColor(Color.Red)
            );
    }
    
    private Raylib_cs.Camera2D ToNativeCamera(Camera2D camera)
    {
        return new Raylib_cs.Camera2D
        {
            Target = camera.Target,
            Offset =  _currentViewport.Center,
            Zoom = camera.Zoom
        };
    }


    private static Raylib_cs.Color ToNativeColor(Color color)
        => new(
            color.R,
            color.G,
            color.B,
            color.A);
}