using System.Numerics;
using DungeonSurvivors.Engine.Rendering;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Raylib;

public class RaylibRenderer(RaylibRenderOptions options) : IRenderer
{
    public void Render(IFrame renderFrame)
    {
        Raylib_cs.Raylib.BeginDrawing();
        Raylib_cs.Raylib.ClearBackground(options.ClearColor);
        
        var camera = UpdateCamera(renderFrame.Camera);
        Raylib_cs.Raylib.BeginMode2D(camera);
        
        foreach (var item in renderFrame.Items())
            DrawItem(item);
        
        Raylib_cs.Raylib.EndMode2D();
        Raylib_cs.Raylib.EndDrawing();
    }
    
    
    private static void DrawItem(RenderItem item)
    {
        switch (item.Type)
        {
            case RenderItemType.Rectangle:
                DrawRectangle(item);
                break;

            case RenderItemType.Circle:
                DrawCircle(item);
                break;

            case RenderItemType.Sprite:
                // później TextureKey -> Texture2D
                break;

            case RenderItemType.Text:
                DrawText(item);
                break;
        }
    }

    private static void DrawRectangle(RenderItem item)
    {
        var topLeft = item.Position - item.Size / 2f;
        Raylib_cs.Raylib.DrawRectangle(
            (int)topLeft.X,
            (int)topLeft.Y,
            (int)item.Size.X,
            (int)item.Size.Y,
            ToRaylibColor(item.Color)
        );
    }
    
    private static void DrawCircle(RenderItem item)
    {
        Raylib_cs.Raylib.DrawCircleLines(
            (int)item.Position.X,
            (int)item.Position.Y,
            item.Size.X,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawText(RenderItem item)
    {
        if (item.Text is null)
            return;

        Raylib_cs.Raylib.DrawText(
            item.Text,
            (int)item.Position.X,
            (int)item.Position.Y,
            item.FontSize,
            ToRaylibColor(item.Color)
        );
    }
    

    private Camera2D UpdateCamera(Cameras.Camera2D camera)
    {
        var offset = camera.Offset;

        if (offset == Vector2.Zero)
        {
            offset = new Vector2(
                Raylib_cs.Raylib.GetScreenWidth() / 2f,
                Raylib_cs.Raylib.GetScreenHeight() / 2f
            );
        }

        return new Camera2D
        {
            Target = camera.Target,
            Offset = offset,
            Rotation = camera.Rotation,
            Zoom = camera.Zoom <= 0f ? 1f : camera.Zoom
        };
    }
    
    private static Color ToRaylibColor(System.Drawing.Color itemColor)
    {
        return new Color(itemColor.R, itemColor.G, itemColor.B, itemColor.A);
    }
}