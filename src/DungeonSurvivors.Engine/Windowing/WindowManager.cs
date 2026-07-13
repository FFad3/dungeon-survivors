namespace DungeonSurvivors.Engine.Windows;

public class WindowManager : IWindowManager
{
    private readonly IWindow _window;

    public WindowManager(IWindow window)
    {
        _window = window;
    }

    public string Title => _window.Title;
    public int Width => _window.Width;
    public int Height => _window.Height;

    public void SetTitle(string title)
    {
        throw new NotImplementedException();
    }
}