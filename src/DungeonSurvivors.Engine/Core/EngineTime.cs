using System.Diagnostics;

namespace DungeonSurvivors.Engine.Core;

/// <summary>
/// Defines timing information used by the engine loop.
///
/// The engine time tracks the elapsed time between frames
/// and the total time since the engine loop started.
/// </summary>
internal interface IEngineTime
{
    float DeltaTime { get; }
    void Start();
    void BeginFrame();
}

/// <summary>
/// Measures frame timing for the engine.
///
/// The EngineTime class calculates the time elapsed between consecutive
/// frames and tracks the total running time of the engine.
/// </summary>
internal sealed class EngineTime : IEngineTime
{
    private readonly Stopwatch _stopwatch = new();
    private double _previousFrameTime;
    public float DeltaTime { get; private set; }

    public void Start()
    {
        _stopwatch.Restart();
        _previousFrameTime = 0f;
        DeltaTime = 0.0f;
    }

    public void BeginFrame()
    {
        if (!_stopwatch.IsRunning)
            throw new InvalidOperationException("Engine time must be started before beginning a frame.");

        var currentTime = _stopwatch.Elapsed.TotalSeconds;
        var elapsed = currentTime - _previousFrameTime;
        _previousFrameTime = currentTime;

        elapsed = Math.Min(elapsed, 0.1);
        DeltaTime = (float)elapsed;
    }
}