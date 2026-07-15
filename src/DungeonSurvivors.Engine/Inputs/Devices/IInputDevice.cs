namespace DungeonSurvivors.Engine.Inputs.Devices;

public interface IInputDevice : IDisposable
{
    IKeyboardDevice Keyboard { get; }

    IMouseDevice Mouse { get; }
}