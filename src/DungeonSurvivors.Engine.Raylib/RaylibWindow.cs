using DungeonSurvivors.Engine.Contracts;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Raylib;

public sealed class RaylibWindow : IWindow
{
    private bool _isCreated;
    private bool _shouldClose;

    public string Title { get; private set; } = string.Empty;
    public int Width { get; private set; }
    public int Height { get; private set; }
    public bool ShouldClose => _shouldClose;

    public void Create(WindowOptions options)
    {
        Title = options.Title;
        Width = options.Width;
        Height = options.Height;

        Raylib_cs.Raylib.InitWindow(Width, Height, Title);
        Raylib_cs.Raylib.SetExitKey(KeyboardKey.Null);
        _isCreated = true;
    }
    
    public void Close()
    {
        _shouldClose = true;
    }

    public void Destroy()
    {
        if (!_isCreated)
        {
            return;
        }

        Raylib_cs.Raylib.CloseWindow();

        _isCreated = false;
        _shouldClose = false;
    }
}