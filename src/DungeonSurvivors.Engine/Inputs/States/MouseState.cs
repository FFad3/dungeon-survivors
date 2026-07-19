using System.Numerics;
using DungeonSurvivors.Engine.Inputs.Snapshots;

namespace DungeonSurvivors.Engine.Inputs.States;

/// <summary>
/// Immutable mouse state captured at a single moment.
/// </summary>
/// <remarks>
/// Buttons are stored as a bitset so the state stays a copyable value
/// that can be kept between frames without allocating.
/// </remarks>
public readonly struct MouseState
{
    private readonly uint _buttons;

    public MouseState(Vector2 position, float wheelDelta, uint buttons)
    {
        Position = position;
        WheelDelta = wheelDelta;
        _buttons = buttons;
    }

    /// <summary>
    /// State with the mouse at the origin and no button pressed.
    /// </summary>
    public static MouseState Empty => default;

    /// <summary>
    /// Cursor position in window pixels.
    /// </summary>
    public Vector2 Position { get; }

    /// <summary>
    /// Wheel movement accumulated during the captured frame.
    /// </summary>
    public float WheelDelta { get; }

    public bool IsDown(MouseButton button)
    {
        var index = (int)button;

        if ((uint)index >= 32)
        {
            return false;
        }

        return (_buttons & (1U << index)) != 0;
    }

    public static uint ButtonBit(MouseButton button) => 1U << (int)button;
}
