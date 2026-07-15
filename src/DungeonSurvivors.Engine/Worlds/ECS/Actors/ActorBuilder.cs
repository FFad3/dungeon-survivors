using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

public readonly struct ActorBuilder
{
    private readonly IComponentStore _components;

    internal ActorBuilder(Actor actor, IComponentStore components)
    {
        Actor = actor;
        _components = components;
    }

    public Actor Actor { get; }

    public ActorBuilder With<T>(in T component)
        where T : struct
    {
        _components.Add(Actor, component);
        return this;
    }

    public Actor Build()
    {
        return Actor;
    }
}