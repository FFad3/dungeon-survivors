namespace DungeonSurvivors.Engine.Systems;

/// <summary>
/// Describes a single registered system: the instance to run, the stage it
/// belongs to, and its order within that stage.
/// </summary>
internal sealed record SystemDescriptor(
    IEngineSystem System,
    UpdateStage Stage,
    int Order);
