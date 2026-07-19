using System.Numerics;
using DungeonSurvivors.Engine.Inputs.Snapshots;

namespace DungeonSurvivors.Engine.Inputs.Devices;

/// <summary>
/// Raw mouse polled from the platform at the moment of the call.
/// The device keeps no history; frame to frame state is owned by
/// <see cref="Input"/>.
/// </summary>
public interface IMouseDevice
{
    /// <summary>
    /// Cursor position in window pixels.
    /// </summary>
    Vector2 Position { get; }

    /// <summary>
    /// Wheel movement since the previous poll.
    /// </summary>
    float WheelDelta { get; }

    bool IsButtonDown(MouseButton button);
}
