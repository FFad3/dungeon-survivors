using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Entities;

public sealed class EntityBuilder
{
    private readonly World _world;
    private readonly List<Action<World, Entity>> _steps = new();
    private readonly HashSet<Type> _componentTypes = new();

    public EntityBuilder(World world)
    {
        _world = world;
    }

    public EntityBuilder With<T>(in T component = default)
        where T : struct, IComponent
    {
        if (!_componentTypes.Add(typeof(T)))
            throw new InvalidOperationException($"Component {typeof(T).Name} is already added.");

        var copy = component;
        _steps.Add((world, entity) =>
            world.Set(entity, copy));

        return this;
    }

    public Entity Build()
    {
        var entity = _world.Create();

        foreach (var step in _steps)
            step(_world, entity);

        return entity;
    }
}