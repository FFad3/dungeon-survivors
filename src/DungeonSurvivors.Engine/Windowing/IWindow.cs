namespace DungeonSurvivors.Engine.Windows;

public interface IWindow
{
    string Title { get; }
    int Width { get; }
    int Height { get; }
    bool ShouldClose { get; }
    void Create(WindowOptions options);
    void Destroy();
}