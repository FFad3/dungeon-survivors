using System.Collections;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.RenderingOld.RenderItems;

namespace DungeonSurvivors.Engine.RenderingOld;

internal sealed class RenderQueue
{
    private int _sequence;
    private readonly Dictionary<Type, object> _queues = new();
    private readonly List<RenderCommandRef> _order = new();

    internal ReadOnlySpan<RenderCommandRef> OrderSpan
        => CollectionsMarshal.AsSpan(_order);

    internal ReadOnlySpan<T> GetSpan<T>()
        where T : struct, IRenderItem
        => CollectionsMarshal.AsSpan(Queue<T>());

    public void Add<T>(T item, int layer)
        where T : struct, IRenderItem
    {
        var queue = Queue<T>();
        var index = queue.Count;

        queue.Add(item);
        _order.Add(new RenderCommandRef(
            typeof(T),
            index,
            layer,
            _sequence++));
    }

    private List<T> Queue<T>()
        where T : struct
    {
        var type = typeof(T);

        if (_queues.TryGetValue(type, out var untypedQueue))
        {
            return (List<T>)untypedQueue;
        }

        var queue = new List<T>();
        _queues.Add(type, queue);

        return queue;
    }

    internal void Clear()
    {
        _sequence = 0;
        _order.Clear();
        foreach (var queue in _queues.Values)
            ((IList)queue).Clear();
    }

    internal void FinalizeForRendering()
    {
        _order.Sort(static (a, b) =>
        {
            var layerCompare = a.Layer.CompareTo(b.Layer);

            return layerCompare != 0 ? layerCompare : a.Sequence.CompareTo(b.Sequence);
        });
    }

    internal ref readonly T Get<T>(in RenderCommandRef commandRef)
        where T : struct, IRenderItem
    {
        if (commandRef.Type != typeof(T))
        {
            throw new InvalidOperationException(
                $"Command kind '{commandRef.Type}' does not match requested render item type '{typeof(T).Name}'.");
        }

        return ref GetSpan<T>()[commandRef.Index];
    }
}