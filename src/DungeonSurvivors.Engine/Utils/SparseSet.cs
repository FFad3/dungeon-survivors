namespace DungeonSurvivors.Engine.Utils;

public class SparseSet
{
    private int[] _sparse;
    private readonly DenseArray<int> _dense;
    public int Count => _dense.Count;

    public SparseSet(int initialCapacity = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(initialCapacity);
        _sparse = new int[initialCapacity];
        _dense = new DenseArray<int>(initialCapacity);
    }

    public int Add(int value)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(value);

        if (Contains(value))
            throw new InvalidOperationException();

        EnsureSparseCapacity(value + 1);

        var index = _dense.Add(value);
        _sparse[value] = index;

        return index;
    }

    public bool Contains(int value)
    {
        if ((uint)value >= (uint)_sparse.Length)
            return false;

        var index = _sparse[value];
        return index < Count && _dense[index] == value;
    }

    public int Remove(int value)
    {
        var index = IndexOf(value);
        var lastIndex = Count - 1;
        var moved = _dense[lastIndex];

        _dense.RemoveSwapBack(index);

        if (index != lastIndex)
            _sparse[moved] = index;

        return index;
    }

    public int IndexOf(int value)
    {
        if ((uint)value >= (uint)_sparse.Length)
            throw new KeyNotFoundException($"Value {value} does not exist.");

        var index = _sparse[value];

        if (index >= Count || _dense[index] != value)
            throw new KeyNotFoundException($"Value {value} does not exist.");

        return index;
    }

    private void EnsureSparseCapacity(int requiredLength)
    {
        if (_sparse.Length >= requiredLength)
            return;

        var newLength = Math.Max(2, _sparse.Length * 2);

        while (newLength < requiredLength)
            newLength *= 2;

        Array.Resize(ref _sparse, newLength);
    }

    public void Clear() => _dense.Clear();
}