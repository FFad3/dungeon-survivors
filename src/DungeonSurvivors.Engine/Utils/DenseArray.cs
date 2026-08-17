namespace DungeonSurvivors.Engine.Utils;

public class DenseArray<T>
{
    private T[] _items;

    public int Count { get; private set; }

    public DenseArray(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialCapacity);
        _items = new T[initialCapacity];
    }

    public int Add(T value)
    {
        EnsureCapacity(Count + 1);

        var index = Count;
        _items[index] = value;
        Count++;

        return index;
    }

    public void RemoveSwapBack(int index)
    {
        if ((uint)index >= (uint)Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        int lastIndex = Count - 1;

        if (index != lastIndex)
            _items[index] = _items[lastIndex];

        _items[lastIndex] = default!;
        Count--;
    }

    public ref T Get(int index)
    {
        if ((uint)index >= (uint)Count)
            throw new ArgumentOutOfRangeException(nameof(index));

        return ref _items[index];
    }

    public ref T this[int index] => ref _items[index];

    private void EnsureCapacity(int requiredLength)
    {
        if (_items.Length >= requiredLength)
            return;

        var newLength = Math.Max(2, _items.Length * 2);

        while (newLength < requiredLength)
            newLength *= 2;

        Array.Resize(ref _items, newLength);
    }

    public void Clear() => Count = 0;

    public Span<T> AsSpan() => _items.AsSpan(0, Count);
}