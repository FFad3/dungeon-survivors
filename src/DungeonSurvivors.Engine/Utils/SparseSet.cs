namespace DungeonSurvivors.Engine.Utils;

public class SparseSet
{
    private const int MissingDenseIndex = -1;

    private int[] _sparse;
    private int[] _dense;

    public SparseSet(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(initialCapacity);

        _sparse = new int[initialCapacity];
        _dense = new int[initialCapacity];

        Array.Fill(_sparse, -1);
    }

    public int Count { get; private set; }
    public ReadOnlySpan<int> Values => _dense.AsSpan(0, Count);

    public int this[int denseIndex] =>
        (uint)denseIndex >= (uint)Count
            ? throw new ArgumentOutOfRangeException(nameof(denseIndex))
            : _dense[denseIndex];

    public int Add(in int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);
        EnsureSparseLength(value + 1);

        if (_sparse[value] != MissingDenseIndex)
            throw new InvalidOperationException($"Element with value: {value} already exists.");

        EnsureDenseLength(Count + 1);

        var denseIndex = Count;
        _dense[Count] = value;
        _sparse[value] = denseIndex;

        Count++;

        return denseIndex;
    }

    public bool Contains(int value) => TryGetDenseIndex(value, out _);

    public bool TryGetDenseIndex(int value, out int denseIndex)
    {
        if (value < 0 || value >= _sparse.Length)
        {
            denseIndex = MissingDenseIndex;
            return false;
        }

        denseIndex = _sparse[value];

        if (denseIndex < 0 || denseIndex >= Count)
            return false;

        return _dense[denseIndex] == value;
    }

    public int ValueAt(int denseIndex)
    {
        if ((uint)denseIndex >= (uint)Count)
            throw new ArgumentOutOfRangeException(nameof(denseIndex));

        return _dense[denseIndex];
    }

    public bool Remove(int value)
    {
        if (!TryGetDenseIndex(value, out var denseIndex))
            return false;
        
        var lastIndex = Count - 1;

        if (denseIndex != lastIndex)
        {
            var lastValue = _dense[lastIndex];

            _dense[denseIndex] = lastValue;
            _sparse[lastValue] = denseIndex;
        }

        _dense[lastIndex] = 0;
        _sparse[value] = MissingDenseIndex;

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

    private void EnsureDenseLength(int requiredLength)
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