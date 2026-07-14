namespace DungeonSurvivors.Engine.Inputs.Devices;

public interface IInputDevice
{
    IKeyboardDevice Keyboard { get; }

    IMouseDevice Mouse { get; }
}