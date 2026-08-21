using DungeonSurvivors.Engine.Worlds.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Queries;

internal sealed class QueryContext
{
    private readonly WorldState _world;
    private readonly ComponentRegistry _components;
    private readonly ArchetypeRegistry _archetypes;

    public QueryContext(
        WorldState world,
        ComponentRegistry components,
        ArchetypeRegistry archetypes)
    {
        _world = world;
        _components = components;
        _archetypes = archetypes;
    }

    public ComponentId GetComponentId<T>() where T : struct
        => _components.GetId<T>();

    public IReadOnlyList<Archetype> GetMatching(
        in QueryDescription description)
        => _archetypes.GetMatching(description);

    public EntityRef GetReference(Entity entity)
        => new(_world, entity);
}
