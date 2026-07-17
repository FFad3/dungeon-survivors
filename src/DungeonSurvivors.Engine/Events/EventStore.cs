namespace DungeonSurvivors.Engine.Events;

public interface IEventStore
{
    void Emit<T>(in T worldEvent) where T : struct;
    ReadOnlySpan<T> Read<T>() where T : struct;
}

internal class EventStore : IEventStore
{
    private readonly Dictionary<Type, IEventBuffer> _eventBuffers = new();

    public void Emit<T>(in T worldEvent) where T : struct
    {
        var buffer = GetOrCreateBuffer<T>();
        buffer.Emit(worldEvent);
    }

    public ReadOnlySpan<T> Read<T>() where T : struct
    {
        var buffer = GetBuffer<T>();
        return buffer is null ? ReadOnlySpan<T>.Empty : buffer.Read();
    }

    internal void Commit()
    {
        foreach (var buffer in _eventBuffers.Values)
            buffer.Commit();
    }

    private EventBuffer<T> GetOrCreateBuffer<T>()
        where T : struct
    {
        var buffer = GetBuffer<T>();

        if (buffer is not null)
            return buffer;

        buffer = new EventBuffer<T>();

        _eventBuffers.Add(typeof(T), buffer);

        return buffer;
    }

    private EventBuffer<T>? GetBuffer<T>()
        where T : struct
    {
        if (!_eventBuffers.TryGetValue(typeof(T), out var buffer))
            return null;


        return (EventBuffer<T>)buffer;
    }
}