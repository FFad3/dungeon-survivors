// using System.Numerics;
// using Camera2D = DungeonSurvivors.Engine.Cameras.Camera2D;
// using Camera2D = DungeonSurvivors.Engine.Rendering.Camera2D;
// using Color = System.Drawing.Color;
//
// namespace DungeonSurvivors.Engine.Raylib;
//
// public class RaylibRendererV2 : IRenderer
// {
//     public void Initialize()
//     {
//     }
//
//     public void BeginFrame() => Raylib_cs.Raylib.BeginDrawing();
//
//     public void Clear(Color color) => Raylib_cs.Raylib.ClearBackground(color.ToRaylibColor());
//
//     public void DrawRectangle(Vector2 position, Vector2 size, Color color)
//     {
//         throw new NotImplementedException();
//     }
//
//     public void EndFrame() => Raylib_cs.Raylib.EndDrawing();
//
//     public void Shutdown()
//     {
//     }
//
//     public void BeginCamera(Camera2D camera) => Raylib_cs.Raylib.BeginMode2D(ToRaylibCamera(camera));
//
//     public void EndCamera() => Raylib_cs.Raylib.EndMode2D();
//
//     private static Raylib_cs.Camera2D ToRaylibCamera(Camera2D camera)
//         => new()
//         {
//             Target = camera.Target,
//             Offset = camera.Offset,
//             Rotation = camera.Rotation,
//             Zoom = camera.Zoom
//         };
// }