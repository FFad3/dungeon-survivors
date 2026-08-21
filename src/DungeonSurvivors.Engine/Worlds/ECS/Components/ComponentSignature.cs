using System.Numerics;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal readonly struct ComponentSignature : IEquatable<ComponentSignature>
{
    private const int WordSize = 64;
    private readonly ulong[]? _mask;
    private ReadOnlySpan<ulong> Bits => _mask ?? [];

    private ComponentSignature(ulong[] mask)
    {
        _mask = mask;
    }
    
    public bool IsEmpty => Bits.Length == 0;
    public static ComponentSignature Empty => default;

    public ComponentSignature With(ComponentId id)
    {
        if (Contains(id))
            return this;

        var wordIndex = id.Value / WordSize;
        var bitIndex = id.Value % WordSize;

        var length = Math.Max(Bits.Length, wordIndex + 1);
        var mask = new ulong[length];

        Bits.CopyTo(mask);

        mask[wordIndex] |= 1UL << bitIndex;

        return new ComponentSignature(mask);
    }

    public ComponentSignature Without(ComponentId id)
    {
        if (!Contains(id))
            return this;

        var mask = Bits.ToArray();

        var wordIndex = id.Value / WordSize;
        var bitIndex = id.Value % WordSize;

        mask[wordIndex] &= ~(1UL << bitIndex);

        return Compress(mask);
    }

    public bool ContainsAll(ComponentSignature other)
    {
        for (var i = 0; i < other.Bits.Length; i++)
        {
            var required = other.GetWord(i);

            if ((GetWord(i) & required) != required)
                return false;
        }

        return true;
    }
    
    public bool ContainsAny(ComponentSignature other)
    {
        var length = Math.Min(Bits.Length, other.Bits.Length);

        for (var i = 0; i < length; i++)
        {
            if ((Bits[i] & other.Bits[i]) != 0)
                return true;
        }

        return false;
    }

    public bool ContainsNone(ComponentSignature other)
        => !ContainsAny(other);

    public bool Contains(ComponentId id)
    {
        var wordIndex = id.Value / WordSize;
        var bitIndex = id.Value % WordSize;

        return (GetWord(wordIndex) & (1UL << bitIndex)) != 0;
    }

    public bool Equals(ComponentSignature other)
    {
        var left = Bits;
        var right = other.Bits;

        if (left.Length != right.Length)
            return false;

        for (var i = 0; i < left.Length; i++)
        {
            if (left[i] != right[i])
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj)
        => obj is ComponentSignature other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();

        for (int i = 0; i < Bits.Length; i++)
        {
            hash.Add(Bits[i]);
        }

        return hash.ToHashCode();
    }
    
    private ulong GetWord(int index)
    {
        if (_mask is null || (uint)index >= (uint)_mask.Length)
            return 0;

        return _mask[index];
    }

    public static bool operator ==(ComponentSignature left, ComponentSignature right) => left.Equals(right);
    public static bool operator !=(ComponentSignature left, ComponentSignature right) => !left.Equals(right);

    public static ComponentSignature operator |(ComponentSignature left, ComponentSignature right)
    {
        var length = Math.Max(left.Bits.Length, right.Bits.Length);
        var mask = new ulong[length];

        for (int i = 0; i < mask.Length; i++)
        {
            mask[i] = left.GetWord(i) | right.GetWord(i);
        }

        return new ComponentSignature(mask);
    }

    public static ComponentSignature operator &(ComponentSignature left, ComponentSignature right)
    {
        var length = Math.Max(left.Bits.Length, right.Bits.Length);
        var mask = new ulong[length];

        for (int i = 0; i < mask.Length; i++)
            mask[i] = left.GetWord(i) & right.GetWord(i);

        return Compress(mask);
    }

    public static ComponentSignature operator ^(ComponentSignature left, ComponentSignature right)
    {
        var length = Math.Max(left.Bits.Length, right.Bits.Length);
        var mask = new ulong[length];

        for (int i = 0; i < mask.Length; i++)
            mask[i] = left.GetWord(i) ^ right.GetWord(i);

        return Compress(mask);
    }
    
    private static ComponentSignature Compress(ulong[] mask)
    {
        var length = mask.Length;

        while (length > 0 && mask[length - 1] == 0)
            length--;

        return length == mask.Length
            ? new ComponentSignature(mask)
            : new ComponentSignature(mask[..length]);
    }

    public Enumerator GetEnumerator() => new(_mask);

    public IEnumerable<ComponentId> GetComponentIds()
    {
        foreach (var id in this)
            yield return id;
    }

    public struct Enumerator
    {
        private readonly ulong[]? _mask;

        private int _wordIndex;
        private ulong _remaining;

        public ComponentId Current { get; private set; }

        internal Enumerator(ulong[]? mask)
        {
            _mask = mask;
            _wordIndex = -1;
            _remaining = 0;
            Current = default;
        }

        public bool MoveNext()
        {
            while (_remaining == 0)
            {
                _wordIndex++;

                if (_mask is null || _wordIndex >= _mask.Length)
                    return false;

                _remaining = _mask[_wordIndex];
            }

            var bitIndex = BitOperations.TrailingZeroCount(_remaining);

            Current = new ComponentId(
                _wordIndex * WordSize + bitIndex
            );

            _remaining &= _remaining - 1;

            return true;
        }
    }
}
