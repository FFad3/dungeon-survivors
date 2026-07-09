using System.Numerics;
using DungeonSurvivors.Engine.Input;

namespace DungeonSurvivors.Game.Input;

/// <summary>
/// Action layer over the engine's device-level <see cref="IInput"/>. Owns the
/// <see cref="GameAction"/> → <see cref="InputKey"/> bindings so gameplay speaks in actions.
/// Cheap value wrapper — build one per read from the frame's input.
/// </summary>
public readonly struct InputActions(IInput input)
{
    private static readonly InputKey[][] Bindings = BuildBindings();

    public bool IsDown(GameAction action)
    {
        foreach (var key in Bindings[(int)action])
        {
            if (input.IsDown(key))
                return true;
        }

        return false;
    }

    public bool WasPressed(GameAction action)
    {
        foreach (var key in Bindings[(int)action])
        {
            if (input.WasPressed(key))
                return true;
        }

        return false;
    }

    public bool WasReleased(GameAction action)
    {
        foreach (var key in Bindings[(int)action])
        {
            if (input.WasReleased(key))
                return true;
        }

        return false;
    }

    /// <summary>Raw move direction, -1..1 per axis (+Y down); MoveInputSystem normalizes it.</summary>
    public Vector2 MoveAxis => new(
        Axis(GameAction.MoveRight, GameAction.MoveLeft),
        Axis(GameAction.MoveDown, GameAction.MoveUp));

    private float Axis(GameAction positive, GameAction negative) =>
        (IsDown(positive) ? 1f : 0f) - (IsDown(negative) ? 1f : 0f);

    private static InputKey[][] BuildBindings()
    {
        var bindings = new InputKey[4][];
        bindings[(int)GameAction.MoveUp] = [InputKey.W, InputKey.Up];
        bindings[(int)GameAction.MoveDown] = [InputKey.S, InputKey.Down];
        bindings[(int)GameAction.MoveLeft] = [InputKey.A, InputKey.Left];
        bindings[(int)GameAction.MoveRight] = [InputKey.D, InputKey.Right];
        return bindings;
    }
}
