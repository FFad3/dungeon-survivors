namespace DungeonSurvivors.Engine.Times;

internal sealed class Clock : IClock
{
    public float DeltaTime { get; }
    public float TotalTime { get; }

    public void Update()
    {
        throw new NotImplementedException();
    }
}