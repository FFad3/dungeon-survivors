using DungeonSurvivors.Engine.Inputs.Snapshots;
using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Systems;

public readonly struct SystemUpdateContext
{
    public SystemUpdateContext(
        IWorldContext worldContext,
        InputSnapshot input,
        float deltaTime)
    {
        WorldContext = worldContext;
        Input = input;
        DeltaTime = deltaTime;
    }

    public IWorldContext WorldContext { get; }
    public InputSnapshot Input { get; }
    public float DeltaTime { get; }
}