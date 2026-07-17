using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.Events;

internal interface IEventBuffer
{
    void Commit();
}

internal sealed class EventBuffer<T> : IEventBuffer
    where T : struct
{
    private List<T> _writeBuffer = [];
    private List<T> _readBuffer = [];

    public ReadOnlySpan<T> Read() => CollectionsMarshal.AsSpan(_readBuffer);

    public void Emit(T @event) => _writeBuffer.Add(@event);

    public void Commit()
    {
        _readBuffer.Clear();
        (_readBuffer, _writeBuffer) = (_writeBuffer, _readBuffer);
    }
}