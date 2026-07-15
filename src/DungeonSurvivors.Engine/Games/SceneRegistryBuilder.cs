using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

internal sealed class SceneRegistryBuilder : ISceneRegistryBuilder
{
    private readonly Dictionary<SceneId, Type> _sceneTypes = [];

    private bool _isBuilt;

    public void Add<TScene>(SceneId sceneId)
        where TScene : class, IScene
    {
        ThrowIfBuilt();
        ValidateSceneId(sceneId);

        Type sceneType = typeof(TScene);

        ValidateSceneType(sceneType);

        if (!_sceneTypes.TryAdd(sceneId, sceneType))
        {
            Type registeredType = _sceneTypes[sceneId];

            throw new InvalidOperationException(
                $"Scene '{sceneId}' is already registered as " +
                $"'{registeredType.FullName}'.");
        }
    }

    internal ISceneRegistry Build()
    {
        ThrowIfBuilt();

        _isBuilt = true;

        var snapshot = new Dictionary<SceneId, Type>(
            _sceneTypes);

        return new SceneRegistry(snapshot);
    }

    private static void ValidateSceneId(SceneId sceneId)
    {
        if (string.IsNullOrWhiteSpace(sceneId.Value))
        {
            throw new ArgumentException(
                "Scene identifier cannot be empty.",
                nameof(sceneId));
        }
    }

    private static void ValidateSceneType(Type sceneType)
    {
        if (sceneType.IsInterface)
        {
            throw new InvalidOperationException($"Scene type '{sceneType.FullName}' cannot be an interface.");
        }

        if (sceneType.IsAbstract)
        {
            throw new InvalidOperationException($"Scene type '{sceneType.FullName}' cannot be abstract.");
        }

        if (sceneType.ContainsGenericParameters)
        {
            throw new InvalidOperationException(
                $"Scene type '{sceneType.FullName}' cannot contain unbound generic parameters.");
        }
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException("Scene registry builder has already been built.");
        }
    }
}