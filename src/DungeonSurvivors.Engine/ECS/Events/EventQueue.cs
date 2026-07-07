using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.ECS.Events;

internal sealed class EventQueue<T> : IEventQueue<T>
    where T : struct
{
    private List<T> _writeEvents = new();
    private List<T> _readEvents = new();

    public Type Type { get; } = typeof(T);

    public ReadOnlySpan<T> Events() => CollectionsMarshal.AsSpan(_readEvents);

    public void Push(T @event)
    {
        _writeEvents.Add(@event);
    }

    public void Commit()
    {
        _readEvents.Clear();
        (_readEvents, _writeEvents) = (_writeEvents, _readEvents);
    }
}