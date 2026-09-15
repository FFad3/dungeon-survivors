using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Windowing;

namespace DungeonSurvivors.Engine.Systems;

public readonly struct SystemUpdateContext
{
    public SystemUpdateContext(
        GameWorld gameWorld,
        IAssetManager assets,
        IEventStore events,
        InputSnapshot input,
        float deltaTime,
        WindowInfo windowInfo)
    {
        GameWorld = gameWorld;
        Assets = assets;
        Events = events;
        Input = input;
        DeltaTime = deltaTime;
        WindowInfo = windowInfo;
    }

    public GameWorld GameWorld { get; }
    public IAssetManager Assets { get; }
    public IEventStore Events { get; }

    public InputSnapshot Input { get; } // Potencjalnie do usuniecia, w przyszlosci przepiac caly input w intencje.
    public float DeltaTime { get; }
    public WindowInfo WindowInfo { get; }
}
