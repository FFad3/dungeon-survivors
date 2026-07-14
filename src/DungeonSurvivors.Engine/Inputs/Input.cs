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

    public IInputSnapshot CaptureSnapshot()
    {
        throw new NotImplementedException();
    }
}