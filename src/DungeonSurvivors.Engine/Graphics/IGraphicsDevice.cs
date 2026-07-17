using System.Drawing;
using DungeonSurvivors.Engine.Rendering_OLD;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Rendering.Views;

namespace DungeonSurvivors.Engine.Graphics;

public interface IGraphicsDevice : IDisposable
{
    void BeginFrame();
    void EndFrame();
    void Clear(Color color);
    void BeginViewport(Viewport viewport);
    void EndViewport();
    void BeginCamera(Camera2D camera);
    void EndCamera();
}