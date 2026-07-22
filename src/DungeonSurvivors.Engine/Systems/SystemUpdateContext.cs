using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Systems;

public readonly struct SystemUpdateContext
{
    public SystemUpdateContext(
        IWorldContext world,
        IAssetManager assets,
        InputSnapshot input,
        float deltaTime)
    {
        World = world;
        Assets = assets;
        Input = input;
        DeltaTime = deltaTime;
    }

    public IWorldContext World { get; }
    public IAssetManager Assets { get; }
    public InputSnapshot Input { get; } // Potencjalnie do usuniecia, w przyszlosci przepiac caly input w intencje.
    public float DeltaTime { get; }
}
