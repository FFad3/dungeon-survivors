using DungeonSurvivors.Engine.Inputs.Snapshots;

namespace DungeonSurvivors.Engine.Inputs;

public interface IInput : IDisposable
{
    //TODO: change for concrete class to prevent boxing
    IInputSnapshot Capture();
}