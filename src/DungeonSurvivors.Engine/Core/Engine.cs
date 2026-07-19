using DungeonSurvivors.Engine.Inputs;
using DungeonSurvivors.Engine.Inputs.Devices;
using DungeonSurvivors.Engine.Rendering;
using DungeonSurvivors.Engine.Windowing;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Core;

public static class Engine
{
    public static EngineHost Create(IWindow window,
        IRenderer renderer,
        IInputDevice inputDevice,
        IReadOnlyList<ISystem> systems)
    {
        var engineTime = new EngineTime();
        var world = new World();
        var input = new Input(inputDevice);

        var engineLoop = new EngineLoop(
            window,
            renderer,
            input,
            engineTime,
            world,
            systems);

        return new EngineHost(engineLoop);
    }
}
