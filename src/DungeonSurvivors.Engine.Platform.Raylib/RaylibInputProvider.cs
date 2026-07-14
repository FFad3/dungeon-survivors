using DungeonSurvivors.Engine.Input_Artur;
using Raylib_cs;

namespace DungeonSurvivors.Engine.Platform.Raylib;

/// <summary>
/// Źródło stanu wejścia oparte na Raylib.
/// </summary>
/// <remarks>
/// Provider tłumaczy klawisze silnika na kody Raylib i odpytuje
/// je w chwili wywołania. Nie przechowuje żadnego stanu —
/// historią klatek zarządza <see cref="InputManager"/>.
/// </remarks>
public sealed class RaylibInputProvider : IInputProvider
{
    private static readonly (Key Key, KeyboardKey Native)[] KeyMap = BuildKeyMap();

    public KeyboardState PollKeyboard()
    {
        Span<Key> keysDown = stackalloc Key[KeyMap.Length];
        var count = 0;

        foreach (var (key, native) in KeyMap)
        {
            if (Raylib_cs.Raylib.IsKeyDown(native))
            {
                keysDown[count++] = key;
            }
        }

        return new KeyboardState(keysDown[..count]);
    }

    private static (Key, KeyboardKey)[] BuildKeyMap()
    {
        var map = new List<(Key, KeyboardKey)>();

        // Litery i cyfry mają ciągłe wartości po obu stronach,
        // więc mapujemy je przesunięciem zamiast wypisywać każdą parę.
        for (var i = 0; i < 26; i++)
        {
            map.Add((Key.A + i, KeyboardKey.A + i));
        }

        for (var i = 0; i < 10; i++)
        {
            map.Add((Key.D0 + i, KeyboardKey.Zero + i));
        }

        map.Add((Key.Up, KeyboardKey.Up));
        map.Add((Key.Down, KeyboardKey.Down));
        map.Add((Key.Left, KeyboardKey.Left));
        map.Add((Key.Right, KeyboardKey.Right));

        map.Add((Key.Space, KeyboardKey.Space));
        map.Add((Key.Enter, KeyboardKey.Enter));
        map.Add((Key.Escape, KeyboardKey.Escape));
        map.Add((Key.Tab, KeyboardKey.Tab));
        map.Add((Key.Backspace, KeyboardKey.Backspace));

        map.Add((Key.LeftShift, KeyboardKey.LeftShift));
        map.Add((Key.RightShift, KeyboardKey.RightShift));
        map.Add((Key.LeftControl, KeyboardKey.LeftControl));
        map.Add((Key.RightControl, KeyboardKey.RightControl));
        map.Add((Key.LeftAlt, KeyboardKey.LeftAlt));
        map.Add((Key.RightAlt, KeyboardKey.RightAlt));

        return map.ToArray();
    }
}
