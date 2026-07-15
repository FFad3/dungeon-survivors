namespace DungeonSurvivors.Engine.Times;

public interface IClock
{
    float DeltaTime { get; }
    void Reset();
    void Update();
}