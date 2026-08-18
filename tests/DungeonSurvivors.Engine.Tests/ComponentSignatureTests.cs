using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Tests;

/// <summary>
/// Exercises the bitset directly with arbitrary <see cref="ComponentId"/>s (via InternalsVisibleTo),
/// so we can cross the 64-bit word boundary without registering 65 real component types.
/// </summary>
internal static class ComponentSignatureTests
{
    private static ComponentId Id(int value) => new(value);

    public static void SingleWordContains()
    {
        var sig = default(ComponentSignature).With(Id(3));

        Check.True(sig.Contains(Id(3)), "bit 3 set");
        Check.False(sig.Contains(Id(2)), "bit 2 not set");
        Check.False(sig.Contains(Id(63)), "bit 63 not set");
    }

    public static void MultiWordContains()
    {
        // Ids 0 (word 0), 64 (word 1), 130 (word 2) — spans three 64-bit words.
        var sig = default(ComponentSignature)
            .With(Id(0))
            .With(Id(64))
            .With(Id(130));

        Check.True(sig.Contains(Id(0)), "bit 0 (word 0)");
        Check.True(sig.Contains(Id(64)), "bit 64 (word 1)");
        Check.True(sig.Contains(Id(130)), "bit 130 (word 2)");

        Check.False(sig.Contains(Id(1)), "bit 1 not set");
        Check.False(sig.Contains(Id(65)), "bit 65 not set");
        Check.False(sig.Contains(Id(129)), "bit 129 not set");
    }

    public static void ContainsAllAcrossWords()
    {
        var sig = default(ComponentSignature).With(Id(1)).With(Id(64)).With(Id(65));
        var required = default(ComponentSignature).With(Id(1)).With(Id(65));
        var missing = default(ComponentSignature).With(Id(1)).With(Id(66));

        Check.True(sig.ContainsAll(required), "has both required bits across words");
        Check.False(sig.ContainsAll(missing), "missing bit 66");
        Check.True(sig.ContainsAll(default), "everything contains the empty signature");
    }

    public static void WithoutClearsAndCompresses()
    {
        var sig = default(ComponentSignature).With(Id(64));
        var cleared = sig.Without(Id(64));

        Check.False(cleared.Contains(Id(64)), "bit 64 cleared");
        Check.True(cleared.Equals(default), "clearing the only high bit compresses back to empty");
    }

    public static void EqualityIgnoresTrailingZeroWords()
    {
        // Same logical bit set, but one was built via a high word that got cleared — must compress equal.
        var direct = default(ComponentSignature).With(Id(0));
        var viaHighWord = default(ComponentSignature).With(Id(0)).With(Id(64)).Without(Id(64));

        Check.True(direct.Equals(viaHighWord), "equal after trailing-zero compression");
        Check.Equal(direct.GetHashCode(), viaHighWord.GetHashCode(), "hash codes match");
    }

    public static void BitwiseOperators()
    {
        var a = default(ComponentSignature).With(Id(0));
        var b = default(ComponentSignature).With(Id(64));

        var union = a | b;
        Check.True(union.Contains(Id(0)) && union.Contains(Id(64)), "OR unions across words");

        var intersect = default(ComponentSignature).With(Id(0)).With(Id(1)) & default(ComponentSignature).With(Id(1));
        Check.True(intersect.Equals(default(ComponentSignature).With(Id(1))), "AND keeps only common bit");

        var xor = a ^ a;
        Check.True(xor.Equals(default), "XOR of equal signatures is empty");
    }

    public static void GetComponentIdsRoundTrips()
    {
        var ids = new[] { Id(0), Id(5), Id(64), Id(200) };

        var sig = default(ComponentSignature);
        foreach (var id in ids)
            sig = sig.With(id);

        var recovered = sig.GetComponentIds().ToHashSet();

        Check.Equal(ids.Length, recovered.Count, "same number of ids recovered");
        foreach (var id in ids)
            Check.True(recovered.Contains(id), $"recovered {id.Value}");
    }
}
