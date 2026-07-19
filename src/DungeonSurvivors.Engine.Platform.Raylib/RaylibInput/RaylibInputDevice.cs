using DungeonSurvivors.Engine.Inputs.Devices;

namespace DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;

/// <summary>
/// Raylib backed input device grouping the keyboard and mouse.
/// </summary>
internal sealed class RaylibInputDevice : IInputDevice
{
    public IKeyboardDevice Keyboard { get; } = new RaylibKeyboardDevice();

    public IMouseDevice Mouse { get; } = new RaylibMouseDevice();

    public void Dispose()
    {
        // Raylib input is polled globally; there is nothing to release.
    }
}
