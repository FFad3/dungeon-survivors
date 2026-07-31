using System.Diagnostics.CodeAnalysis;

namespace DungeonSurvivors.Engine.Utils;

public class DualKeyDictionary<TKey1, TKey2, TValue>
    where TKey1 : notnull
    where TKey2 : notnull
{
    private readonly Func<TValue, TKey1> _firstKeySelector;
    private readonly Func<TValue, TKey2> _secondKeySelector;
    private readonly Dictionary<TKey1, TValue> _first = new();
    private readonly Dictionary<TKey2, TValue> _second = new();

    public DualKeyDictionary(Func<TValue, TKey1> firstKeySelector, Func<TValue, TKey2> secondKeySelector)
    {
        if (typeof(TKey1) == typeof(TKey2))
            throw new InvalidOperationException(
                "TKey1 and TKey2 must be different types.");

        _firstKeySelector = firstKeySelector;
        _secondKeySelector = secondKeySelector;
    }

    public int Count => _first.Count;
    public bool IsEmpty => Count == 0;
    public TValue this[TKey1 key] => _first[key];
    public TValue this[TKey2 key] => _second[key];

    public void Add(TValue value)
    {
        var firstKey = _firstKeySelector(value);
        if (ContainsKey(firstKey))
            throw new ArgumentException("First key already exists.");

        var secondKey = _secondKeySelector(value);
        if (ContainsKey(secondKey))
            throw new ArgumentException("Second key already exists.");

        _first.Add(firstKey, value);
        _second.Add(secondKey, value);
    }

    public bool TryAdd(TValue value)
    {
        var firstKey = _firstKeySelector(value);
        var secondKey = _secondKeySelector(value);

        if (_first.ContainsKey(firstKey) ||
            _second.ContainsKey(secondKey))
            return false;

        _first.Add(firstKey, value);
        _second.Add(secondKey, value);

        return true;
    }

    public bool TryGetValue(TKey1 key, [MaybeNullWhen(false)] out TValue value) => _first.TryGetValue(key, out value);
    public bool TryGetValue(TKey2 key, [MaybeNullWhen(false)] out TValue value) => _second.TryGetValue(key, out value);
    public bool ContainsKey(TKey1 key) => _first.ContainsKey(key);
    public bool ContainsKey(TKey2 key) => _second.ContainsKey(key);

    public bool Remove(TValue value)
    {
        var firstKey = _firstKeySelector(value);
        var secondKey = _secondKeySelector(value);

        if (!_first.ContainsKey(firstKey) || !_second.ContainsKey(secondKey))
            return false;

        RemoveInternal(firstKey, secondKey);
        return true;
    }

    private void RemoveInternal(TKey1 firstKey, TKey2 secondKey)
    {
        _first.Remove(firstKey);
        _second.Remove(secondKey);
    }

    public bool Remove(TKey1 key)
    {
        if (!_first.TryGetValue(key, out var value))
            return false;

        var secondKey = _secondKeySelector(value);

        _first.Remove(key);
        _second.Remove(secondKey);

        return true;
    }

    public bool Remove(TKey2 key)
    {
        if (!_second.TryGetValue(key, out var value))
            return false;

        var firstKey = _firstKeySelector(value);

        _first.Remove(firstKey);
        _second.Remove(key);

        return true;
    }

    public void Clear()
    {
        _first.Clear();
        _second.Clear();
    }
}