using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Inputs.Snapshots;

namespace DungeonSurvivors.Engine.Inputs;

/// <summary>
/// Read input device to produce snapshot
/// </summary>
public class Input : IInput
{
    private readonly IInputDevice _device;

    public Input(IInputDevice device)
    {
        _device = device;
    }

    public IInputSnapshot Capture()
    {
        //TODO:Implement this in proper way
        return new MockedInputSnapshot();
    }

    public void Dispose()
    {
        // TODO release managed resources here
    }
}


internal sealed class MockedInputSnapshot : IInputSnapshot
{
    public IKeyboardSnapshot Keyboard { get; }
    public IMouseSnapshot Mouse { get; }
}