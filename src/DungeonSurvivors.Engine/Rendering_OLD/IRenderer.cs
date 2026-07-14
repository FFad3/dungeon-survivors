using System.Drawing;
using DungeonSurvivors.Engine.Core;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Windows;

namespace DungeonSurvivors.Engine.Rendering;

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