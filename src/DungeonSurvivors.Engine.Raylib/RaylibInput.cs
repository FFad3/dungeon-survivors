using DungeonSurvivors.Engine.Input;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Raylib;

/// <summary>
/// Raylib input adapter (mirror of RaylibRenderer). Samples keys once per frame and computes
/// edges from the previous frame; a bitmask indexed by <see cref="InputKey"/> holds the state.
/// </summary>
public sealed class RaylibInput : IInput
{
    private static readonly InputKey[] AllKeys = Enum.GetValues<InputKey>();

    private uint _current;
    private uint _previous;

    public void NewFrame()
    {
        _previous = _current;

        uint state = 0;
        foreach (var key in AllKeys)
        {
            if (Raylib_cs.Raylib.IsKeyDown(ToKeyboardKey(key)))
                state |= 1u << (int)key;
        }

        _current = state;
    }

    public bool IsDown(InputKey key) => (_current & Bit(key)) != 0;

    public bool WasPressed(InputKey key) =>
        (_current & Bit(key)) != 0 && (_previous & Bit(key)) == 0;

    public bool WasReleased(InputKey key) =>
        (_current & Bit(key)) == 0 && (_previous & Bit(key)) != 0;

    private static uint Bit(InputKey key) => 1u << (int)key;

    private static KeyboardKey ToKeyboardKey(InputKey key) => key switch
    {
        InputKey.W => KeyboardKey.W,
        InputKey.A => KeyboardKey.A,
        InputKey.S => KeyboardKey.S,
        InputKey.D => KeyboardKey.D,
        InputKey.Up => KeyboardKey.Up,
        InputKey.Down => KeyboardKey.Down,
        InputKey.Left => KeyboardKey.Left,
        InputKey.Right => KeyboardKey.Right,
        _ => throw new ArgumentOutOfRangeException(nameof(key), key, null),
    };
}
