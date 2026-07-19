using DungeonSurvivors.Engine.Graphics;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine;

public interface IPlatform
{
    IWindowFactory Windows { get; }
    IGraphicsDeviceFactory Graphics { get; }
   // IInputDeviceFactory Devices { get; }
}