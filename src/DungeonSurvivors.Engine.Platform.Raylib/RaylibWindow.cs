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
        
        var flags = ConfigFlags.VSyncHint |
                    ConfigFlags.Msaa4xHint |
                    ConfigFlags.HighDpiWindow;
        
        Raylib_cs.Raylib.SetConfigFlags(flags);
        
        Raylib_cs.Raylib.InitWindow(
            settings.Info.Width,
            settings.Info.Height,
            settings.Title);

        if (!Raylib_cs.Raylib.IsWindowReady())
            throw new InvalidOperationException("Raylib failed to create the window.");
        
        if (settings.Mode == WindowMode.Fullscreen)
            EnterFullscreen();

        Raylib_cs.Raylib.SetTargetFPS(144);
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
    
    private static void EnterFullscreen()
    {
        var monitor = Raylib_cs.Raylib.GetCurrentMonitor();

        var width = Raylib_cs.Raylib.GetMonitorWidth(monitor);
        var height = Raylib_cs.Raylib.GetMonitorHeight(monitor);

        Raylib_cs.Raylib.SetWindowMonitor(monitor);
        Raylib_cs.Raylib.SetWindowSize(width, height);
        Raylib_cs.Raylib.ToggleFullscreen();
    }
}