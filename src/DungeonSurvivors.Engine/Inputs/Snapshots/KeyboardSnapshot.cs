using DungeonSurvivors.Engine.Inputs.States;

namespace DungeonSurvivors.Engine.Inputs.Snapshots;

/// <summary>
/// Keyboard view for a single frame, built from the current and previous
/// device state so it can answer edge queries (pressed / released).
/// </summary>
/// <remarks>
/// The instance is reused by <see cref="Input"/>; only the backing states
/// are swapped each frame, which keeps <see cref="Input.Capture"/> free of
/// per frame allocations.
/// </remarks>
public sealed class KeyboardSnapshot
{
    private KeyboardState _current = KeyboardState.Empty;
    private KeyboardState _previous = KeyboardState.Empty;

    internal void Update(KeyboardState current, KeyboardState previous)
    {
        _current = current;
        _previous = previous;
    }

    public bool IsKeyDown(Key key) => _current.IsDown(key);

    public bool WasKeyPressed(Key key) =>
        _current.IsDown(key) && !_previous.IsDown(key);

    public bool WasKeyReleased(Key key) =>
        !_current.IsDown(key) && _previous.IsDown(key);
}