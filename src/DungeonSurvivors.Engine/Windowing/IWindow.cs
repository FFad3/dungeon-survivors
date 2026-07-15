namespace DungeonSurvivors.Engine.Windowing;

public interface IWindow : IWindowInfo, IDisposable
{
    bool ShouldClose { get; }
    void ProcessEvents();
    void Close();
}