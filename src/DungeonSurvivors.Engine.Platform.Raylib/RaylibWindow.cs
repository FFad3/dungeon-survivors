using DungeonSurvivors.Engine.Windowing;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

public sealed class RaylibWindow : IWindow
{
    private bool _closeRequested;
    private bool _isDisposed;

    public RaylibWindow(WindowSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Title))
            throw new ArgumentException("Window title cannot be empty.", nameof(settings));

        Raylib_cs.Raylib.InitWindow(
            settings.Size.Width,
            settings.Size.Height,
            settings.Title);

        if (!Raylib_cs.Raylib.IsWindowReady())
            throw new InvalidOperationException("Raylib failed to create the window.");

        Raylib_cs.Raylib.SetExitKey(KeyboardKey.Null);
    }

    public WindowSize Size
    {
        get
        {
            ObjectDisposedException.ThrowIf(_isDisposed, this);

            return new WindowSize(
                Raylib_cs.Raylib.GetScreenWidth(),
                Raylib_cs.Raylib.GetScreenHeight());
        }
    }

    public bool ShouldClose => _closeRequested || !_isDisposed && Raylib_cs.Raylib.WindowShouldClose();

    public void ProcessEvents()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        Raylib_cs.Raylib.PollInputEvents();
    }

    public void Close()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        _closeRequested = true;
    }

    public void Dispose()
    {
        if (_isDisposed)
        {
            return;
        }

        _closeRequested = true;

        if (Raylib_cs.Raylib.IsWindowReady())
        {
            Raylib_cs.Raylib.CloseWindow();
        }

        _isDisposed = true;
    }
}