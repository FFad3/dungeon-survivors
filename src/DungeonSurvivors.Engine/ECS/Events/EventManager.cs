namespace DungeonSurvivors.Engine.ECS.Events;

internal sealed class EventManager
{
    private readonly Dictionary<Type, IEventQueue> _queues = new();

    public void Emit<T>(T @event)
        where T : struct
        => Queue<T>().Push(@event);

    public void Commit()
    {
        foreach (var (_, queue) in _queues)
            queue.Commit();
    }

    private IEventQueue<T> Queue<T>()
        where T : struct
    {
        var type = typeof(T);

        if (_queues.TryGetValue(type, out var untypedQueue))
            return (IEventQueue<T>)untypedQueue;

        var newStorage = new EventQueue<T>();
        _queues.Add(type, newStorage);
        return newStorage;
    }

    public ReadOnlySpan<T> Events<T>() where T : struct
        => Queue<T>().Events();
}