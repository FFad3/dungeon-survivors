namespace DungeonSurvivors.Engine.Scenes;

internal sealed class SceneRegistry(IReadOnlyDictionary<SceneId, Type> sceneTypes) : ISceneRegistry
{
    public Type GetSceneType(SceneId sceneId)
        => sceneTypes.TryGetValue(sceneId, out var sceneType)
            ? sceneType
            : throw new InvalidOperationException($"Scene {sceneId} is not registered.");

    public bool Contains(SceneId sceneId)
        => sceneTypes.ContainsKey(sceneId);
}