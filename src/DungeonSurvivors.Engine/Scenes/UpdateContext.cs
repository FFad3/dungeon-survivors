using DungeonSurvivors.Engine.Input_Artur;

namespace DungeonSurvivors.Engine.Scenes;

public readonly record struct UpdateContext(
    float DeltaTime,
    InputSnapshot Input);