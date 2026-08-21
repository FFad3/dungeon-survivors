namespace DungeonSurvivors.Engine.Windowing;

public interface IWindow : IDisposable
{
    bool ShouldClose { get; }
    void ProcessEvents();
    WindowInfo Info { get; }
}