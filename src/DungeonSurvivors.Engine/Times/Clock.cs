using System.Diagnostics;

namespace DungeonSurvivors.Engine.Times;

internal sealed class Clock : IClock
{
    private long _previousTimestamp;

    public float DeltaTime { get; private set; }

    public void Reset()
    {
        _previousTimestamp = Stopwatch.GetTimestamp();
        DeltaTime = 0.0f;
    }

    public void Update()
    {
        long currentTimestamp = Stopwatch.GetTimestamp();

        DeltaTime = (float)Stopwatch
            .GetElapsedTime(_previousTimestamp, currentTimestamp)
            .TotalSeconds;

        _previousTimestamp = currentTimestamp;
    }
}