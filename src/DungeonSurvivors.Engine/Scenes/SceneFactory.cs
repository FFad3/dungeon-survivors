namespace DungeonSurvivors.Engine.Scenes;

internal class SceneFactory : ISceneFactory
{
    private readonly ISceneRegistry _registry;

    public SceneFactory(ISceneRegistry registry)
    {
        _registry = registry;
    }

    public IScene Create(SceneId sceneId)
    {
        var sceneType = _registry.GetSceneType(sceneId);

        var instance = Activator.CreateInstance(sceneType);

        if (instance is not IScene scene)
        {
            throw new InvalidOperationException($"Could not create scene '{sceneId}' of type '{sceneType.FullName}'.");
        }

        return scene;
    }
}