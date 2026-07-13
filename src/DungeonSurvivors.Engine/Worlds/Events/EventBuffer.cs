using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Worlds.Events;

public class EventBuffer<T> : IEventBuffer
    where T : struct
{
    private List<T> _writeBuffer = [];
    private List<T> _readBuffer = [];

    public int ReadCount => _readBuffer.Count;
    public int PendingCount => _writeBuffer.Count;

    public ReadOnlySpan<T> Read() => CollectionsMarshal.AsSpan(_readBuffer);

    public void Emit(T @event) => _writeBuffer.Add(@event);

    public void Commit()
    {
        _readBuffer.Clear();
        (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
    }
}