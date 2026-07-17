namespace DungeonSurvivors.Engine.Core;

/// <summary>
/// Represents the main entry point of the engine.
///
/// The EngineHost is responsible for controlling the lifetime of the engine,
/// including starting, running, and shutting down all engine components.
/// </summary>
public sealed class EngineHost
{
    private readonly IEngineLoop _engineLoop;

    internal EngineHost(IEngineLoop engineLoop)
    {
        _engineLoop = engineLoop;
    }

    public bool IsRunning => _engineLoop.IsRunning;

    public void Run()
    {
        _engineLoop.Run();
    }

    public void Stop()
    {
        _engineLoop.Stop();
    }
}