using DungeonSurvivors.Engine.Windowing;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

public sealed class RaylibWindow : IWindow
{
    private bool _isDisposed;

    public RaylibWindow(WindowSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.Title))
            throw new ArgumentException("Window title cannot be empty.", nameof(settings));

        Raylib_cs.Raylib.SetTargetFPS(144);
        
        Raylib_cs.Raylib.SetConfigFlags(
            ConfigFlags.VSyncHint |
            ConfigFlags.Msaa4xHint | ConfigFlags.HighDpiWindow);
        
        Raylib_cs.Raylib.InitWindow(
            settings.Info.Width,
            settings.Info.Height,
            settings.Title);

        if (!Raylib_cs.Raylib.IsWindowReady())
            throw new InvalidOperationException("Raylib failed to create the window.");

        Raylib_cs.Raylib.SetExitKey(KeyboardKey.Null);
    }

    public bool ShouldClose => !_isDisposed && Raylib_cs.Raylib.WindowShouldClose();

    public void ProcessEvents()
    {
        ObjectDisposedException.ThrowIf(_isDisposed, this);

        Raylib_cs.Raylib.PollInputEvents();
    }

    public WindowInfo Info => new(
        Raylib_cs.Raylib.GetScreenWidth(),
        Raylib_cs.Raylib.GetScreenHeight()
    );

    public void Dispose()
    {
        if (_isDisposed)
            return;

        if (Raylib_cs.Raylib.IsWindowReady())
            Raylib_cs.Raylib.CloseWindow();

        _isDisposed = true;
    }
}