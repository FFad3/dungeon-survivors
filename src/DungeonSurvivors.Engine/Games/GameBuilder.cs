using DungeonSurvivors.Engine.Scenes;

namespace DungeonSurvivors.Engine.Games;

internal sealed class GameBuilder : IGameBuilder
{
    private readonly SceneRegistryBuilder _sceneRegistryBuilder = new();
    private readonly SystemScheduleBuilder _systemScheduleBuilder = new();

    private SceneId? _initialSceneId;
    private bool _isBuilt;

    public ISceneRegistryBuilder Scenes => _sceneRegistryBuilder;

    public ISystemScheduleBuilder Systems => _systemScheduleBuilder;
    
    internal GameDefinition Build()
    {
        ThrowIfBuilt();

        if (_initialSceneId is not { } initialSceneId)
        {
            throw new InvalidOperationException(
                "Initial scene has not been configured.");
        }

        var scenes = _sceneRegistryBuilder.Build();

        if (!scenes.Contains(initialSceneId))
        {
            throw new InvalidOperationException(
                $"Initial scene '{initialSceneId}' is not registered.");
        }

        var systems = _systemScheduleBuilder.Build();

        _isBuilt = true;

        return new GameDefinition(
            initialSceneId,
            scenes,
            systems);
    }

    public void UseInitialScene(SceneId sceneId)
    {
        ThrowIfBuilt();
        ValidateSceneId(sceneId);

        if (_initialSceneId is not null)
        {
            throw new InvalidOperationException(
                $"Initial scene has already been configured as " +
                $"'{_initialSceneId.Value}'.");
        }

        _initialSceneId = sceneId;
    }

    private static void ValidateSceneId(SceneId sceneId)
    {
        if (string.IsNullOrWhiteSpace(sceneId.Value))
        {
            throw new ArgumentException(
                "Initial scene identifier cannot be empty.",
                nameof(sceneId));
        }
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException(
                "Game builder has already been built.");
        }
    }
}