using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Queries;

internal sealed class QueryContext
{
    private readonly WorldState _world;
    private readonly EntityRegistry _entities;
    private readonly ComponentRegistry _components;
    private readonly ArchetypeRegistry _archetypes;

    public QueryContext(
        WorldState world,
        EntityRegistry entities,
        ComponentRegistry components, 
        ArchetypeRegistry archetypes)
    {
        _world = world;
        _entities = entities;
        _components = components;
        _archetypes = archetypes;
    }

    public ComponentId GetComponentId<T>() where T : struct
        => _components.GetId<T>();

    public IReadOnlyList<Archetype> GetMatching(
        in QueryDescription description)
        => _archetypes.GetMatching(description);

    public EntityRef GetReference(EntityId entityId)
        => new(_world, _entities.Get(entityId));
}