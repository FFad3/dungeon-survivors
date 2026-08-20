using DungeonSurvivors.Engine.Worlds.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds.ECS.Components;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Engine.Worlds.ECS.Queries;

namespace DungeonSurvivors.Engine.Worlds.ECS;

internal sealed class WorldState
{
    private readonly EntityRegistry _entities = new();
    private readonly ComponentRegistry _components = new();
    private readonly ArchetypeRegistry _archetypes;
    private readonly QueryContext _queryContext;

    public WorldState()
    {
        _archetypes = new ArchetypeRegistry(_components);
        
        _queryContext = new QueryContext(
            this,
            _entities,
            _components,
            _archetypes);
    }

    public Entity Create()
    {
        var archetype = _archetypes.Get(ComponentSignature.Empty);
        var entity = _entities.Create();

        var row = archetype.Add(entity.Id);
        var location = EntityLocation.Create(archetype, row);

        _entities.SetLocation(entity.Id, location);

        return entity;
    }

    internal bool Has<T>(Entity entity) where T : struct
    {
        if (!IsAlive(entity))
            return false;

        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);

        return location.Archetype.Has(componentId);
    }

    internal ref T Get<T>(Entity entity) where T : struct
    {
        EnsureAlive(entity);

        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);

        if (!location.Archetype.Has(componentId))
            throw new InvalidOperationException($"Entity {entity} does not contain component {typeof(T).Name}.");

        return ref location.Archetype.GetComponent<T>(componentId, location.Row);
    }

    internal bool Contains<T>(Entity entity, in T component) where T : struct
    {
        if (!IsAlive(entity))
            return false;

        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);

        if (!location.Archetype.Has(componentId))
            return false;

        ref var stored = ref location.Archetype.GetComponent<T>(componentId, location.Row);

        return EqualityComparer<T>.Default.Equals(stored, component);
    }

    internal void Set<T>(Entity entity, in T component) where T : struct
    {
        EnsureAlive(entity);
        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);

        var sourceArchetype = location.Archetype;
        var sourceIndex = location.Row;

        if (sourceArchetype.Has(componentId))
        {
            sourceArchetype.GetComponent<T>(componentId, sourceIndex) = component;
            return;
        }

        var destSignature = sourceArchetype.ComponentSignature.With(componentId);
        var destination = Move(entity, location, destSignature);
        destination.Archetype.GetComponent<T>(componentId, destination.Row) = component;
    }

    internal void Remove<T>(Entity entity) where T : struct
    {
        EnsureAlive(entity);

        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);

        var sourceArchetype = location.Archetype;

        if (!sourceArchetype.Has(componentId))
            return;

        var destSignature = sourceArchetype.ComponentSignature.Without(componentId);
        Move(entity, location, destSignature);
    }

    internal bool Destroy(Entity entity)
    {
        if (!IsAlive(entity))
            return false;

        var location = _entities.GetLocation(entity);

        RemoveFromArchetype(location);
        _entities.Destroy(entity);

        return true;
    }

    private void EnsureAlive(Entity entity)
    {
        if (!IsAlive(entity))
            throw new InvalidOperationException($"{entity} is not alive.");
    }

    internal bool IsAlive(Entity entity) => _entities.IsAlive(entity);

    private EntityLocation Move(
        Entity entity,
        EntityLocation source,
        ComponentSignature destinationSignature)
    {
        var destinationArchetype = _archetypes.Get(destinationSignature);
        var destinationRow = destinationArchetype.Add(entity.Id);

        source.Archetype.CopyRowTo(source.Row, destinationArchetype, destinationRow);
        var movedEntity = source.Archetype.RemoveSwapBack(source.Row);

        var destination = EntityLocation.Create(destinationArchetype, destinationRow);
        _entities.SetLocation(entity.Id, destination);

        if (movedEntity is not null)
            _entities.SetLocation(movedEntity.Value, source);

        return destination;
    }

    private void RemoveFromArchetype(EntityLocation location)
    {
        var movedEntityId = location.Archetype.RemoveSwapBack(location.Row);

        if (movedEntityId is not null)
        {
            _entities.SetLocation(movedEntityId.Value, location);
        }
    }
    
    internal Query CreateQuery() => new(_queryContext,QueryDescription.Empty);
}