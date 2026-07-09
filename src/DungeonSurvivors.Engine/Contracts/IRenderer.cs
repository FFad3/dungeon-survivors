using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Cameras;

namespace DungeonSurvivors.Engine.Contracts;

public interface IRenderer
{
    void Initialize();
    void BeginFrame();
    void Clear(Color color);
    void DrawRectangle(Vector2 position, Vector2 size, Color color);
    void EndFrame();
    void Shutdown();

    void BeginCamera(Camera2D camera);
    void EndCamera();
}