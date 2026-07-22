namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal sealed class SparseSet<T>
    where T : struct
{
    private const int MissingDenseIndex = -1;

    private readonly Func<T, int> _getId;
    private int[] _sparse; // T -> dense Index
    private T[] _dense; // _denseIndex -> T 

    public SparseSet(Func<T, int> getId, int initialCapacity = 16)
    {
        ArgumentNullException.ThrowIfNull(getId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);

        _getId = getId;
        _sparse = new int[initialCapacity];
        _dense = new T[initialCapacity];

        Array.Fill(_sparse, -1);
    }

    public int Count { get; private set; }
    public ReadOnlySpan<T> Values => _dense.AsSpan(0, Count);

    public T this[int denseIndex] =>
        (uint)denseIndex >= (uint)Count
            ? throw new ArgumentOutOfRangeException(nameof(denseIndex))
            : _dense[denseIndex];

    public int Add(in T value)
    {
        var id = _getId(value);

        ArgumentOutOfRangeException.ThrowIfNegative(id);
        EnsureSparseLength(id + 1);

        if (_sparse[id] != MissingDenseIndex)
            throw new InvalidOperationException($"Element with ID {id} already exists.");

        EnsureDenseLenght(Count + 1);

        var denseIndex = Count;
        _dense[Count] = value;
        _sparse[id] = denseIndex;

        Count++;

        return denseIndex;
    }

    public bool Contains(in T value) => TryGetDenseIndex(value, out _);

    public bool TryGetDenseIndex(in T value, out int denseIndex)
    {
        var id = _getId(value);

        if (id < 0 || id >= _sparse.Length)
        {
            denseIndex = MissingDenseIndex;
            return false;
        }

        denseIndex = _sparse[id];

        if (denseIndex < 0 || denseIndex >= Count)
            return false;

        return EqualityComparer<T>.Default.Equals(_dense[denseIndex], value);
    }

    public T ValueAt(int denseIndex)
    {
        if ((uint)denseIndex >= (uint)Count)
            throw new ArgumentOutOfRangeException(nameof(denseIndex));

        return _dense[denseIndex];
    }

    public bool Remove(in T value)
    {
        if (!TryGetDenseIndex(value, out var denseIndex))
            return false;

        var id = _getId(value);
        var lastIndex = Count - 1;

        if (denseIndex != lastIndex)
        {
            var lastValue = _dense[lastIndex];
            var lastId = _getId(lastValue);

            _dense[denseIndex] = lastValue;
            _sparse[lastId] = denseIndex;
        }

        _dense[lastIndex] = default;
        _sparse[id] = MissingDenseIndex;

        Count--;

        return true;
    }

    public void Clear()
    {
        Array.Fill(_sparse, MissingDenseIndex);
        Array.Clear(_dense, 0, Count);

        Count = 0;
    }

    private void EnsureSparseLength(int requiredLength)
    {
        if (_sparse.Length >= requiredLength)
            return;

        var oldLength = _sparse.Length;
        var newLength = oldLength;

        while (newLength < requiredLength)
            newLength *= 2;

        Array.Resize(ref _sparse, newLength);
        Array.Fill(
            _sparse,
            MissingDenseIndex,
            oldLength,
            newLength - oldLength);
    }

    private void EnsureDenseLenght(int requiredLength)
    {
        if (_dense.Length >= requiredLength)
        {
            return;
        }

        var newLength = _dense.Length;

        while (newLength < requiredLength)
            newLength *= 2;

        Array.Resize(ref _dense, newLength);
    }
}