namespace DungeonSurvivors.Engine.Worlds.Events;

public interface IWorldEvents
{
    void Emit<T>(in T worldEvent) where T : struct;
    ReadOnlySpan<T> Read<T>() where T : struct;
}