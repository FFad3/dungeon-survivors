using DungeonSurvivors.Engine.Scenes;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

internal sealed record GameDefinition(
    SceneId InitialScene,
    ISceneRegistry Scenes,
    ISystemScheduler Systems);