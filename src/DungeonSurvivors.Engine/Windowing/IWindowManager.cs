namespace DungeonSurvivors.Engine.Windows;

public interface IWindowManager
{
    string Title { get; }
    int Width { get; }
    int Height { get; }

    void SetTitle(string title);
}