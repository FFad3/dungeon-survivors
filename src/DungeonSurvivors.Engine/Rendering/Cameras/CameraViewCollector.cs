using System.Numerics;
using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Rendering.Frames;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Rendering.Cameras;

internal sealed class CameraViewCollector
{
    public void Collect(GameWorld gameWorld, RenderFrame frame, in WindowInfo windowInfo)
    {
        var outputSize = new Vector2(windowInfo.Width, windowInfo.Height);

        gameWorld.Query()
            .ForEach<Transform2D, Camera2DComponent, CameraOutputComponent>((_, transforms, cameraSettings,
                cameraOutputs) =>
            {
                for (int i = 0; i < transforms.Length; i++)
                {
                    var viewport = ToViewPort(
                        cameraOutputs[i].Viewport,
                        outputSize);

                    var renderCamera = new Camera2D(
                        viewport.Center,
                        transforms[i].Position,
                        0f, // should be from transform
                        cameraSettings[i].Zoom);

                    frame.AddView(
                        renderCamera,
                        viewport,
                        cameraOutputs[i].Order);
                }
            });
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