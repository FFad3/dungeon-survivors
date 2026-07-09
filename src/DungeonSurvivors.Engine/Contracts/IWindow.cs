namespace DungeonSurvivors.Engine.Contracts;

/// <summary>
/// Controlls platform window
/// </summary>
public interface IWindow
{
    string Title { get;}
    int Width { get; }
    int Height { get; }
    bool ShouldClose { get; }
    void Create(WindowOptions options);
    void Close();
    void Destroy();
}