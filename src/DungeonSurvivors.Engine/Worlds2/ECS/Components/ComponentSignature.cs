namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

internal readonly struct ComponentSignature : IEquatable<ComponentSignature>
{
    private const int WordSize = 64;
    private readonly ulong[]? _mask;
    private ReadOnlySpan<ulong> Bits => _mask ?? [];

    private ComponentSignature(ulong[] mask)
    {
        _mask = mask;
    }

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

        foreach (var word in Bits)
            hash.Add(word);

        return hash.ToHashCode();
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

    public IEnumerable<ComponentId> GetComponentIds()
    {
        if (_mask is null)
            yield break;

        for (var wordIndex = 0; wordIndex < _mask.Length; wordIndex++)
        {
            var word = _mask[wordIndex];

            for (var bitIndex = 0; bitIndex < WordSize; bitIndex++)
            {
                var bit = 1UL << bitIndex;

                if ((word & bit) == 0)
                    continue;

                var componentId = wordIndex * WordSize + bitIndex;

                yield return new ComponentId(componentId);
            }
        }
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
}