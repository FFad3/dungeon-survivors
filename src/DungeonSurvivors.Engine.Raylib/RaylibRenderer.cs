using System.Numerics;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.RenderItems;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Raylib;

public class RaylibRenderer(RaylibRenderOptions options) : IRenderer
{
    public void Render(IFrame renderFrame)
    {
        Raylib_cs.Raylib.BeginDrawing();
        Raylib_cs.Raylib.ClearBackground(options.ClearColor);

        var camera = UpdateCamera(renderFrame.Camera);
        var order = renderFrame.Order;

        // World items draw under the camera transform, Screen items straight to the
        // frame. Because the queue is sorted by layer and Screen layers sit at the
        // top, this is normally a single World→Screen switch; the toggle stays
        // correct for any interleaving all the same.
        var cameraActive = false;

        for (int i = 0; i < order.Length; i++)
        {
            var wantsCamera = order[i].Space == RenderSpace.World;

            if (wantsCamera && !cameraActive)
            {
                Raylib_cs.Raylib.BeginMode2D(camera);
                cameraActive = true;
            }
            else if (!wantsCamera && cameraActive)
            {
                Raylib_cs.Raylib.EndMode2D();
                cameraActive = false;
            }

            DrawItem(renderFrame, in order[i]);
        }

        if (cameraActive)
            Raylib_cs.Raylib.EndMode2D();

        Raylib_cs.Raylib.EndDrawing();
    }


    private static void DrawItem(IFrame frame, in RenderCommandRef commandRef)
    {
        if (commandRef.Type == typeof(CircleFilledRenderItem))
        {
            ref readonly var item = ref frame.Get<CircleFilledRenderItem>(in commandRef);
            DrawFilledCircle(in item);
            return;
        }

        if (commandRef.Type == typeof(CircleOutlineRenderItem))
        {
            ref readonly var item = ref frame.Get<CircleOutlineRenderItem>(in commandRef);
            DrawCircleOutline(in item);
            return;
        }

        if (commandRef.Type == typeof(SquareFilledRenderItem))
        {
            ref readonly var item = ref frame.Get<SquareFilledRenderItem>(in commandRef);
            DrawFilledSquare(in item);
            return;
        }

        if (commandRef.Type == typeof(SquareOutlineRenderItem))
        {
            ref readonly var item = ref frame.Get<SquareOutlineRenderItem>(in commandRef);
            DrawSquareOutline(in item);
            return;
        }

        if (commandRef.Type == typeof(RectangleFilledRenderItem))
        {
            ref readonly var item = ref frame.Get<RectangleFilledRenderItem>(in commandRef);
            DrawFilledRectangle(in item);
            return;
        }

        if (commandRef.Type == typeof(RectangleOutlineRenderItem))
        {
            ref readonly var item = ref frame.Get<RectangleOutlineRenderItem>(in commandRef);
            DrawRectangleOutline(in item);
            return;
        }

        if (commandRef.Type == typeof(LineRenderItem))
        {
            ref readonly var item = ref frame.Get<LineRenderItem>(in commandRef);
            DrawLine(in item);
            return;
        }

        if (commandRef.Type == typeof(TextRenderItem))
        {
            ref readonly var item = ref frame.Get<TextRenderItem>(in commandRef);
            DrawText(in item);
            return;
        }

        throw new ArgumentOutOfRangeException(
            nameof(commandRef.Type),
            commandRef.Type,
            "Unsupported render item type.");
    }

    private static void DrawLine(in LineRenderItem item)
    {
        Raylib_cs.Raylib.DrawLineEx(
            item.StartPos,
            item.EndPos,
            item.Thickness,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawRectangleOutline(in RectangleOutlineRenderItem item)
    {
        var topLeft = item.Center - item.Size / 2f;
        var rectangle = new Rectangle(topLeft, item.Size);

        Raylib_cs.Raylib.DrawRectangleLinesEx(
            rectangle,
            item.Thickness,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawFilledRectangle(in RectangleFilledRenderItem item)
    {
        var topLeft = item.Center - item.Size/ 2f;
        var rectangle = new Rectangle(topLeft, item.Size);
        Raylib_cs.Raylib.DrawRectangleRec(
            rectangle,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawSquareOutline(in SquareOutlineRenderItem item)
    {
        var halfSize = item.Size / 2f;

        var rectangle = new Rectangle(
            item.Center.X - halfSize,
            item.Center.Y - halfSize,
            item.Size,
            item.Size);

        Raylib_cs.Raylib.DrawRectangleLinesEx(
            rectangle,
            item.Thickness,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawFilledSquare(in SquareFilledRenderItem item)
    {
        var halfSize = item.Size / 2f;

        var rectangle = new Rectangle(
            item.Center.X - halfSize,
            item.Center.Y - halfSize,
            item.Size,
            item.Size);

        Raylib_cs.Raylib.DrawRectangleRec(
            rectangle,
            ToRaylibColor(item.Color)
        );
    }

    private static void DrawCircleOutline(in CircleOutlineRenderItem item)
    {
        if (item.Thickness <= 1f)
        {
            Raylib_cs.Raylib.DrawCircleLinesV(
                item.Center,
                item.Radius,
                ToRaylibColor(item.Color));

            return;
        }

        Raylib_cs.Raylib.DrawRing(
            item.Center,
            item.Radius - item.Thickness / 2f,
            item.Radius + item.Thickness / 2f,
            0f,
            360f,
            64,
            ToRaylibColor(item.Color));
    }

    private static void DrawFilledCircle(in CircleFilledRenderItem item)
    {
        Raylib_cs.Raylib.DrawCircleV(
            item.Center,
            item.Radius,
            ToRaylibColor(item.Color));
    }

    private static void DrawText(in TextRenderItem item)
    {
        Raylib_cs.Raylib.DrawText(
            item.Text,
            (int)item.Position.X,
            (int)item.Position.Y,
            item.FontSize,
            ToRaylibColor(item.Color));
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