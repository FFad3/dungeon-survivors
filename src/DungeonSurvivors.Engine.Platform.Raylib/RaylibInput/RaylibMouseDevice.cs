using System.Numerics;
using DungeonSurvivors.Engine.Inputs.Devices;
using EngineMouseButton = DungeonSurvivors.Engine.Inputs.Snapshots.MouseButton;
using RaylibMouseButton = Raylib_cs.MouseButton;

namespace DungeonSurvivors.Engine.Platform.Raylib.RaylibInput;

/// <summary>
/// Raylib backed mouse polled at the moment of the call; keeps no history.
/// </summary>
internal sealed class RaylibMouseDevice : IMouseDevice
{
    public Vector2 Position => Raylib_cs.Raylib.GetMousePosition();

    public float WheelDelta => Raylib_cs.Raylib.GetMouseWheelMove();

    public bool IsButtonDown(EngineMouseButton button)
    {
        return button switch
        {
            EngineMouseButton.Left => Raylib_cs.Raylib.IsMouseButtonDown(RaylibMouseButton.Left),
            EngineMouseButton.Right => Raylib_cs.Raylib.IsMouseButtonDown(RaylibMouseButton.Right),
            EngineMouseButton.Middle => Raylib_cs.Raylib.IsMouseButtonDown(RaylibMouseButton.Middle),
            _ => false,
        };
    }
}
