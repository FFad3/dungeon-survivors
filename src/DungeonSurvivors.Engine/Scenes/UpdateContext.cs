using DungeonSurvivors.Engine.Input;

namespace DungeonSurvivors.Engine.Scenes;

public readonly record struct UpdateContext(
    float DeltaTime,
    InputSnapshot Input);