using DungeonSurvivors.Engine.Input;

namespace DungeonSurvivors.Engine.Systems;

/// <summary>Per-frame services handed to every update system.</summary>
public readonly struct UpdateContext(float deltaTime, IInput input)
{
    public float DeltaTime { get; } = deltaTime;
    public IInput Input { get; } = input;
}
