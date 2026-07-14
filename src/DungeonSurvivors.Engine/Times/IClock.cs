namespace DungeonSurvivors.Engine.Times;

public interface IClock
{
    float DeltaTime { get; }
    float TotalTime { get; }
    void Update();
}