using System.Numerics;
using DungeonSurvivors.Engine.Inputs.States;

namespace DungeonSurvivors.Engine.Inputs.Snapshots;

/// <summary>
/// Mouse view for a single frame, built from the current and previous
/// device state so it can answer edge queries (pressed / released).
/// </summary>
/// <remarks>
/// Reused by <see cref="Input"/>; only the backing states are swapped
/// each frame.
/// </remarks>
public sealed class MouseSnapshot
{
    private MouseState _current = MouseState.Empty;
    private MouseState _previous = MouseState.Empty;

    internal void Update(MouseState current, MouseState previous)
    {
        _current = current;
        _previous = previous;
    }

    public Vector2 Position => _current.Position;

    public float WheelDelta => _current.WheelDelta;

    public bool IsButtonDown(MouseButton button) => _current.IsDown(button);

    public bool WasButtonPressed(MouseButton button) =>
        _current.IsDown(button) && !_previous.IsDown(button);

    public bool WasButtonReleased(MouseButton button) =>
        !_current.IsDown(button) && _previous.IsDown(button);
}
