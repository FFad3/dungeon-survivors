using DungeonSurvivors.Engine.Inputs.Snapshots;

namespace DungeonSurvivors.Engine.Inputs.States;

/// <summary>
/// Immutable keyboard state captured at a single moment.
/// </summary>
/// <remarks>
/// The state is a bitset of pressed keys, so copying it or keeping the
/// previous frame around does not allocate.
/// </remarks>
public readonly struct KeyboardState
{
    private const int BitsPerWord = 64;
    private const int MaxKeys = 4 * BitsPerWord;

    private readonly ulong _bits0;
    private readonly ulong _bits1;
    private readonly ulong _bits2;
    private readonly ulong _bits3;

    /// <summary>
    /// State in which no key is pressed.
    /// </summary>
    public static KeyboardState Empty => default;

    public KeyboardState(ReadOnlySpan<Key> keysDown)
    {
        foreach (var key in keysDown)
        {
            var index = (int)key;

            if ((uint)index >= MaxKeys)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(keysDown),
                    key,
                    "Key value does not fit in the keyboard state.");
            }

            var bit = 1UL << (index % BitsPerWord);

            switch (index / BitsPerWord)
            {
                case 0: _bits0 |= bit; break;
                case 1: _bits1 |= bit; break;
                case 2: _bits2 |= bit; break;
                default: _bits3 |= bit; break;
            }
        }
    }

    public bool IsDown(Key key)
    {
        var index = (int)key;

        if ((uint)index >= MaxKeys)
        {
            return false;
        }

        var word = (index / BitsPerWord) switch
        {
            0 => _bits0,
            1 => _bits1,
            2 => _bits2,
            _ => _bits3,
        };

        return (word & (1UL << (index % BitsPerWord))) != 0;
    }
}
