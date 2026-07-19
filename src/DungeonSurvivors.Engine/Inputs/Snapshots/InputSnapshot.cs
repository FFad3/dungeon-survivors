namespace DungeonSurvivors.Engine.Inputs.Snapshots;

/// <summary>
/// Immutable input view for a single frame, exposing keyboard and mouse.
/// </summary>
/// <remarks>
/// Reused by <see cref="Input"/>: the same instance is returned every frame
/// and its keyboard / mouse snapshots are refreshed in place.
/// </remarks>
public sealed class InputSnapshot
{
    public InputSnapshot(KeyboardSnapshot keyboard, MouseSnapshot mouse)
    {
        Keyboard = keyboard;
        Mouse = mouse;
    }

    public KeyboardSnapshot Keyboard { get; }

    public MouseSnapshot Mouse { get; }
}
