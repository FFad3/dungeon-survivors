using System.Collections;
using System.Numerics;

namespace DungeonSurvivors.Engine.ECS.Components;

public readonly struct ComponentSignature : IEquatable<ComponentSignature>, IEnumerable<ComponentId>
{
    const int WordSize = sizeof(ulong) * 8;
    private readonly ulong[]? _mask;
    public int Length => _mask?.Length ?? 0;
    public static ComponentSignature Empty => default;

    private ComponentSignature(ulong[] mask)
    {
        _mask = mask;
    }

    public ComponentSignature With(ComponentId componentId)
    {
        if (Contains(componentId))
            return this;

        var wordIndex = componentId.Value / WordSize;
        var bitIndex = componentId.Value % WordSize;

        var length = Math.Max(Length, wordIndex + 1);
        var mask = new ulong[length];

        _mask?.CopyTo(mask, 0);
        mask[wordIndex] |= (1UL << bitIndex);

        return new ComponentSignature(mask);
    }

    public ComponentSignature Without(ComponentId componentId)
    {
        if (!Contains(componentId))
            return this;

        var mask = new ulong[Length];
        _mask?.CopyTo(mask, 0);

        var wordIndex = componentId.Value / WordSize;
        var bitIndex = componentId.Value % WordSize;

        mask[wordIndex] &= ~(1UL << bitIndex);
        mask = Compress(mask);

        return new ComponentSignature(mask);
    }

    public ComponentSignature Except(ComponentSignature other)
    {
        var mask = new ulong[Length];
        for (int i = 0; i < Length; i++)
        {
            mask[i] = GetWord(i) & ~other.GetWord(i);
        }

        mask = Compress(mask);
        return new ComponentSignature(mask);
    }

    public ComponentSignature Union(ComponentSignature other)
    {
        var mask = new ulong[Math.Max(Length, other.Length)];

        for (var i = 0; i < mask.Length; i++)
            mask[i] = GetWord(i) | other.GetWord(i);

        return new ComponentSignature(mask);
    }

    public bool Overlaps(ComponentSignature other)
    {
        for (var i = 0; i < other.Length; i++)
        {
            var required = other.GetWord(i);

            if ((GetWord(i) & required) > 0)
                return true;
        }

        return false;
    }

    public bool ContainsAll(ComponentSignature other)
    {
        for (var i = 0; i < other.Length; i++)
        {
            var required = other.GetWord(i);

            if ((GetWord(i) & required) != required)
                return false;
        }

        return true;
    }

    public bool Contains(ComponentId componentId)
    {
        var word = GetWord(componentId.Value / WordSize);
        var bitIndex = componentId.Value % WordSize;
        return (word & (1UL << bitIndex)) != 0;
    }

    private ulong GetWord(int wordIndex)
    {
        if (_mask is null || wordIndex >= _mask.Length)
            return 0UL;

        return _mask[wordIndex];
    }

    private static ulong[] Compress(ulong[] mask)
    {
        var length = mask.Length;

        while (length > 0 && mask[length - 1] == 0)
            length--;

        return length == mask.Length ? mask : mask[..length];
    }

    public IEnumerator<ComponentId> GetEnumerator() => new Enumerator(_mask);

    public override bool Equals(object? obj)
    {
        return obj is ComponentSignature other && Equals(other);
    }

    public bool Equals(ComponentSignature other)
    {
        if (Length != other.Length)
            return false;

        for (int i = 0; i < Length; i++)
        {
            if (GetWord(i) != other.GetWord(i))
                return false;
        }

        return true;
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        for (int i = 0; i < Length; i++)
            hash.Add(GetWord(i));

        return hash.ToHashCode();
    }

    IEnumerator IEnumerable.GetEnumerator() => new Enumerator(_mask);


    private struct Enumerator : IEnumerator<ComponentId>
    {
        private readonly ulong[]? _mask;

        private int _wordIndex;
        private ulong _word;

        object? IEnumerator.Current => Current;
        public ComponentId Current { get; private set; }

        internal Enumerator(ulong[]? mask)
        {
            _mask = mask;
            _wordIndex = -1;
            _word = 0;
            Current = default;
        }

        public bool MoveNext()
        {
            while (_word == 0)
            {
                _wordIndex++;

                if (_mask is null || _wordIndex >= _mask.Length)
                    return false;

                _word = _mask[_wordIndex];
            }

            var bit = BitOperations.TrailingZeroCount(_word);

            Current = new ComponentId(
                _wordIndex * WordSize + bit
            );

            // clear lowest set bit
            _word &= _word - 1;

            return true;
        }

        public void Reset()
        {
            _wordIndex = -1;
            _word = 0;
            Current = default;
        }

        public void Dispose()
        {
            // TODO release managed resources here
        }
    }
}