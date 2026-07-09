using System.Collections;
using System.Runtime.InteropServices;
using DungeonSurvivors.Engine.Rendering.RenderItems;

namespace DungeonSurvivors.Engine.Rendering;

internal sealed class RenderQueue
{
    private int _sequence;
    private readonly Dictionary<Type, object> _queues = new();
    private readonly List<RenderCommandRef> _order = new();
    // Parallel to _order: the packed sort key for each command. Kept separate so
    // FinalizeForRendering can sort a contiguous ulong span with no delegate.
    private readonly List<ulong> _keys = new();

    internal ReadOnlySpan<RenderCommandRef> OrderSpan
        => CollectionsMarshal.AsSpan(_order);

    internal ReadOnlySpan<T> GetSpan<T>()
        where T : struct, IRenderItem
        => CollectionsMarshal.AsSpan(Queue<T>());

    public void Add<T>(T item, int layer, float depth, RenderSpace space)
        where T : struct, IRenderItem
    {
        var queue = Queue<T>();
        var index = queue.Count;

        queue.Add(item);
        _order.Add(new RenderCommandRef(typeof(T), index, space));
        _keys.Add(RenderSortKey.Create(layer, depth, _sequence++));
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
        _keys.Clear();
        foreach (var queue in _queues.Values)
            ((IList)queue).Clear();
    }

    internal void FinalizeForRendering()
    {
        // Single numeric sort over the packed keys, reordering _order in tandem.
        // No delegate, no per-frame allocation; the sequence bits in each key make
        // ties fully determined, so the unstable introsort is still deterministic.
        CollectionsMarshal.AsSpan(_keys).Sort(CollectionsMarshal.AsSpan(_order));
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