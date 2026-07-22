namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

public sealed class ActorBuilder
{
    private readonly EcsWorld _ecs;
    private readonly List<Action<Actor>> _componentInitializers = [];
    private bool _isBuilt;

    internal ActorBuilder(EcsWorld ecs)
    {
        _ecs = ecs;
    }


    public ActorBuilder With<T>(T component) where T : struct
    {
        EnsureNotBuilt();

        _componentInitializers.Add((actor) => _ecs.Add(actor, component));

        return this;
    }

    public Actor Build()
    {
        EnsureNotBuilt();
        _isBuilt = true;

        var actor = _ecs.CreateActorCore();

        try
        {
            foreach (var initializeComponent in _componentInitializers)
            {
                initializeComponent(actor);
            }

            return actor;
        }
        catch (Exception e)
        {
            _ecs.DestroyActor(actor);
            throw;
        }
    }

    private void EnsureNotBuilt()
    {
        if (_isBuilt)
            throw new InvalidOperationException("Actor builder has been used.");
    }
}