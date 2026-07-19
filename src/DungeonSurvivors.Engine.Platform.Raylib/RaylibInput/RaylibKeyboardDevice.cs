using DungeonSurvivors.Engine.Inputs.Devices;
using EngineKey = DungeonSurvivors.Engine.Inputs.Snapshots.Key;
using RaylibKey = Raylib_cs.KeyboardKey;

namespace DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;

/// <summary>
/// Raylib backed keyboard. Translates engine keys to Raylib codes and polls
/// them at the moment of the call; it keeps no history of its own.
/// </summary>
internal sealed class RaylibKeyboardDevice : IKeyboardDevice
{
    private static readonly RaylibKey[] KeyMap = BuildKeyMap();

    public bool IsKeyDown(EngineKey key)
    {
        var index = (int)key;

        if ((uint)index >= (uint)KeyMap.Length)
        {
            return false;
        }

        var native = KeyMap[index];

        return native != RaylibKey.Null && Raylib_cs.Raylib.IsKeyDown(native);
    }

    // Indexed by (int)EngineKey so lookup is a single array read.
    private static RaylibKey[] BuildKeyMap()
    {
        var values = Enum.GetValues<EngineKey>();
        var map = new RaylibKey[values.Length];

        // Letters and digits are contiguous on both sides, so map them by
        // offset instead of listing every pair.
        for (var i = 0; i < 26; i++)
        {
            map[(int)(EngineKey.A + i)] = RaylibKey.A + i;
        }

        for (var i = 0; i < 10; i++)
        {
            map[(int)(EngineKey.D0 + i)] = RaylibKey.Zero + i;
        }

        map[(int)EngineKey.Up] = RaylibKey.Up;
        map[(int)EngineKey.Down] = RaylibKey.Down;
        map[(int)EngineKey.Left] = RaylibKey.Left;
        map[(int)EngineKey.Right] = RaylibKey.Right;

        map[(int)EngineKey.Space] = RaylibKey.Space;
        map[(int)EngineKey.Enter] = RaylibKey.Enter;
        map[(int)EngineKey.Escape] = RaylibKey.Escape;
        map[(int)EngineKey.Tab] = RaylibKey.Tab;
        map[(int)EngineKey.Backspace] = RaylibKey.Backspace;

        map[(int)EngineKey.LeftShift] = RaylibKey.LeftShift;
        map[(int)EngineKey.RightShift] = RaylibKey.RightShift;
        map[(int)EngineKey.LeftControl] = RaylibKey.LeftControl;
        map[(int)EngineKey.RightControl] = RaylibKey.RightControl;
        map[(int)EngineKey.LeftAlt] = RaylibKey.LeftAlt;
        map[(int)EngineKey.RightAlt] = RaylibKey.RightAlt;

        return map;
    }
}
