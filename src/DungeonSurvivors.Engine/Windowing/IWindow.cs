namespace DungeonSurvivors.Engine.Windowing;

public interface IWindow : IDisposable
{
    bool ShouldClose { get; }
    void ProcessEvents();
    WindowSize Size { get; }
}