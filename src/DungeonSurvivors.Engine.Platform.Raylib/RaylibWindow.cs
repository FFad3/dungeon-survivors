using DungeonSurvivors.Engine.Windows;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

public sealed class RaylibWindow : IWindow
{
    private bool _isCreated;

    private string _title = string.Empty;
    private int _width;
    private int _height;

    public string Title => _title;

    public int Width =>
        _isCreated
            ? Raylib_cs.Raylib.GetScreenWidth()
            : _width;

    public int Height =>
        _isCreated
            ? Raylib_cs.Raylib.GetScreenHeight()
            : _height;

    public bool ShouldClose =>
        _isCreated &&
        Raylib_cs.Raylib.WindowShouldClose();

    public void Create(WindowOptions options)
    {
        if (_isCreated)
        {
            throw new InvalidOperationException("Window has already been created.");
        }

        _title = options.Title;
        _width = options.Width;
        _height = options.Height;

        Raylib_cs.Raylib.InitWindow(
            _width,
            _height,
            _title);

        if (!Raylib_cs.Raylib.IsWindowReady())
        {
            throw new InvalidOperationException("Raylib failed to create the window.");
        }

        Raylib_cs.Raylib.SetExitKey(
            KeyboardKey.Null);

        _isCreated = true;
    }

    public void Destroy()
    {
        if (!_isCreated)
        {
            return;
        }

        Raylib_cs.Raylib.CloseWindow();

        _isCreated = false;
    }
}