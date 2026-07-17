using System.Drawing;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Views;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Rendering_OLD;

public interface IRenderer
{
    void Initialize(IWindow window);
    void BeginFrame();
    void Clear(Color color);
    void BeginViewport(Viewport viewport);
    void BeginCamera(Camera2D camera);
    void EndCamera();
    void EndViewport();
    void EndFrame();
    void Shutdown();
    void DrawRectangle();
}