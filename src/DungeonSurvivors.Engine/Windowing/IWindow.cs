namespace DungeonSurvivors.Engine.Windowing;

public interface IWindow : IViewport, IDisposable
{
    bool ShouldClose { get; }
    void ProcessEvents();
    void Close();
}