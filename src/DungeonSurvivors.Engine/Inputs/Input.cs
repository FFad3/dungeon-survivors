using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Inputs.States;

namespace DungeonSurvivors.Engine.Inputs;

/// <summary>
/// Reads an input device once per frame and turns its raw state into an
/// immutable snapshot the game can query.
/// </summary>
/// <remarks>
/// The device is stateless, so <see cref="Input"/> owns the frame history:
/// it keeps the current and previous state and hands them to a reused
/// snapshot, which lets it answer edge queries (pressed / released) without
/// allocating each frame.
/// </remarks>
public sealed class Input
{
    private static readonly Key[] AllKeys = BuildAllKeys();
    private static readonly MouseButton[] AllButtons = Enum.GetValues<MouseButton>();

    private readonly IInputDevice _device;

    private readonly KeyboardSnapshot _keyboard = new();
    private readonly MouseSnapshot _mouse = new();
    private readonly InputSnapshot _snapshot;

    private KeyboardState _currentKeyboard = KeyboardState.Empty;
    private MouseState _currentMouse = MouseState.Empty;
    

    public Input(IInputDevice device)
    {
        ArgumentNullException.ThrowIfNull(device);
        _device = device;
        _snapshot = new InputSnapshot(_keyboard, _mouse);
    }

    /// <summary>
    /// The most recently captured snapshot, without advancing the frame state.
    /// </summary>
    public InputSnapshot Current => _snapshot;

    public InputSnapshot Capture()
    {
        var previousKeyboard = _currentKeyboard;
        var previousMouse = _currentMouse;

        _currentKeyboard = PollKeyboard();
        _currentMouse = PollMouse();

        _keyboard.Update(_currentKeyboard, previousKeyboard);
        _mouse.Update(_currentMouse, previousMouse);

        return _snapshot;
    }

    private KeyboardState PollKeyboard()
    {
        var keyboard = _device.Keyboard;

        Span<Key> keysDown = stackalloc Key[AllKeys.Length];
        var count = 0;

        foreach (var key in AllKeys)
        {
            if (keyboard.IsKeyDown(key))
            {
                keysDown[count++] = key;
            }
        }

        return new KeyboardState(keysDown[..count]);
    }

    private MouseState PollMouse()
    {
        var mouse = _device.Mouse;

        uint buttons = 0;
        foreach (var button in AllButtons)
        {
            if (mouse.IsButtonDown(button))
            {
                buttons |= MouseState.ButtonBit(button);
            }
        }

        return new MouseState(mouse.Position, mouse.WheelDelta, buttons);
    }
    
    private static Key[] BuildAllKeys()
    {
        var keys = new List<Key>();

        foreach (var key in Enum.GetValues<Key>())
        {
            if (key != Key.Unknown)
            {
                keys.Add(key);
            }
        }

        return keys.ToArray();
    }
}
