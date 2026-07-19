namespace DungeonSurvivors.Engine.Inputs.Snapshots;

/// <summary>
/// Platform independent mouse buttons recognised by the engine.
/// </summary>
/// <remarks>
/// Mapping to native codes is the responsibility of the platform
/// <see cref="Devices.IMouseDevice"/>.
/// </remarks>
public enum MouseButton
{
    Left = 0,
    Right,
    Middle,
}
