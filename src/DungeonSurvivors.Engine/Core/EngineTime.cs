using System.Diagnostics;

namespace DungeonSurvivors.Engine.Core;

[Obsolete]
public sealed class EngineTime
{
    private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

    private double _previousTime;

    public float DeltaTime { get; private set; }

    public float TotalTime { get; private set; }

    public void Update()
    {
        var currentTime = _stopwatch.Elapsed.TotalSeconds;

        DeltaTime = (float)(currentTime - _previousTime);
        TotalTime = (float)currentTime;

        _previousTime = currentTime;
    }

    public void Reset()
    {
        _stopwatch.Reset();
        DeltaTime = 0;
        TotalTime = 0;
        _previousTime = 0;
    }
}