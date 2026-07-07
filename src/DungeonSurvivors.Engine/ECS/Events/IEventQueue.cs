namespace DungeonSurvivors.Engine.ECS.Events;

public interface IEventQueue
{
    void Commit();
}

public interface IEventQueue<T> : IEventQueue
    where T : struct
{
    public Type Type { get; }
    ReadOnlySpan<T> Events();
    void Push(T @event);
}