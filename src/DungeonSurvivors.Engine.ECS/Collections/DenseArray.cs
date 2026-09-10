using System.Runtime.InteropServices;

namespace DungeonSurvivors.Engine.ECS.Collections;

public class DenseArray<T>(int initialCapacity = 8)
{
    private readonly List<T> _items = new(initialCapacity);
    public int Count => _items.Count;
    public ref T this[int index] => ref CollectionsMarshal.AsSpan(_items)[index];
    public void Add(T item) => _items.Add(item);
    public ref T Get(int index) => ref CollectionsMarshal.AsSpan(_items)[index];
    public Span<T> AsSpan() => CollectionsMarshal.AsSpan(_items);
    public ReadOnlySpan<T> AsReadonlySpan() => CollectionsMarshal.AsSpan(_items);

    public bool Erase(int index, out T movedItem)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, _items.Count);

        var last = _items.Count - 1;
        var moved = index != last;

        movedItem = moved ? _items[last] : default!;

        if (moved)
            _items[index] = movedItem;

        _items.RemoveAt(last);
        return moved;
    }
}