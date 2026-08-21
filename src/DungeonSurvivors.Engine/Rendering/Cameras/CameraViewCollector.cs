using System.Numerics;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

internal sealed class CameraViewCollector
{
    public void Collect(World world, RenderFrame frame, in WindowInfo windowInfo)
    {
        var outputSize = new Vector2(windowInfo.Width, windowInfo.Height);

        foreach (var cameraRef in world.Query()
                     .With<Transform2D>()
                     .With<Camera2DComponent>()
                     .With<CameraOutputComponent>()
                )
        {
            ref readonly var transform = ref cameraRef.Get<Transform2D>();
            ref readonly var cameraSettings = ref cameraRef.Get<Camera2DComponent>();
            ref readonly var cameraOutput = ref cameraRef.Get<CameraOutputComponent>();

            var viewport = ToViewPort(cameraOutput.Viewport, outputSize);

            var renderCamera = new Camera2D(
                viewport.Center,
                transform.Position,
                0f, // should be from transform
                cameraSettings.Zoom);

            frame.AddView(renderCamera, viewport, cameraOutput.Order);
        }
    }

    private static Viewport ToViewPort(in NormalizedViewport viewport, in Vector2 windowSize)
    {
        var normalizedTopLeft = viewport.Position;
        var normalizedBottomRight = viewport.Position + viewport.Size;

        var pixelTopLeft = normalizedTopLeft * windowSize;
        var pixelBottomRight = normalizedBottomRight * windowSize;

        var left = (int)MathF.Round(pixelTopLeft.X);
        var top = (int)MathF.Round(pixelTopLeft.Y);
        var right = (int)MathF.Round(pixelBottomRight.X);
        var bottom = (int)MathF.Round(pixelBottomRight.Y);

        return new Viewport(
            X: left,
            Y: top,
            Width: right - left,
            Height: bottom - top);
    }
}