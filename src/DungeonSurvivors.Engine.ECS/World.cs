using DungeonSurvivors.Engine.ECS.Archetypes;
using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.ECS.Queries;

namespace DungeonSurvivors.Engine.ECS;

public class World
{
    private readonly ComponentRegistry _components;
    private readonly EntityRegistry _entities;
    private readonly ArchetypeRegistry _archetypes;
    private readonly QuerySystem _queryExecutor;

    public World()
    {
        _components = new();
        _entities = new();
        _archetypes = new(_components);
        _queryExecutor = new(_components, _archetypes);
    }

    public Entity Create()
    {
        var entity = _entities.Create();
        var archetype = _archetypes.Empty;

        var row = archetype.Add(entity);

        var location = new EntityLocation(archetype.Id, row);
        _entities.SetLocation(entity, location);

        return entity;
    }

    public bool Destroy(Entity entity)
    {
        if (!_entities.IsAlive(entity))
            return false;

        var location = _entities.GetLocation(entity);
        var archetype = _archetypes.Get(location.ArchetypeId);

        if (archetype.Erase(location.Row, out var moved))
            _entities.SetLocation(moved, location);

        return _entities.Destroy(entity);
    }

    public ref T Get<T>(Entity entity) where T : struct, IComponent
    {
        var location = _entities.GetLocation(entity);
        var archetype = _archetypes.Get(location.ArchetypeId);
        var componentId = _components.GetId<T>();

        var column = archetype.GetComponents<T>(componentId);
        return ref column.Get(location.Row);
    }

    public void Set<T>(Entity entity, T component) where T : struct, IComponent
    {
        var location = _entities.GetLocation(entity);
        var source = _archetypes.Get(location.ArchetypeId);
        var componentId = _components.GetId<T>();

        // Already in this archetype: overwrite in place, there is nothing to migrate.
        if (source.Has(componentId))
        {
            var column = source.GetComponents<T>(componentId);
            column.Get(location.Row) = component;
            return;
        }

        var signature = source.Signature.With(componentId);
        var destination = _archetypes.GetOrCreate(signature);

        //Copy
        var destinationRow = destination.Add(entity);
        source.CopyRowTo(location.Row, destination, destinationRow);
        destination.GetComponents<T>(componentId).Get(destinationRow) = component;

        var moved = source.Erase(location.Row, out var movedEntity);

        if (moved)
            _entities.SetLocation(movedEntity, location);

        _entities.SetLocation(entity, new EntityLocation(destination.Id, destinationRow));
    }

    public bool Remove<T>(Entity entity) where T : struct, IComponent
    {
        var location = _entities.GetLocation(entity);
        var source = _archetypes.Get(location.ArchetypeId);
        var componentId = _components.GetId<T>();

        if (!source.Has(componentId))
            return false;

        var signature = source.Signature.Without(componentId);
        var destination = _archetypes.GetOrCreate(signature);

        //Copy
        var destinationRow = destination.Add(entity);
        source.CopyRowTo(location.Row, destination, destinationRow);

        var moved = source.Erase(location.Row, out var movedEntity);
        if (moved)
            _entities.SetLocation(movedEntity, location);

        _entities.SetLocation(entity, new EntityLocation(destination.Id, destinationRow));

        return true;
    }

    public bool Has<T>(Entity entity) where T : struct, IComponent
    {
        var componentId = _components.GetId<T>();
        var location = _entities.GetLocation(entity);
        var archetype = _archetypes.Get(location.ArchetypeId);
        return archetype.Has(componentId);
    }

    public bool IsAlive(Entity entity) => _entities.IsAlive(entity);

    public QueryBuilder Query() => new(_queryExecutor);

    public EntityBuilder CreateEntity() => new(this);

    public EntityRef GetRef(Entity entity)
    {
        if (!_entities.IsAlive(entity))
            throw new InvalidOperationException("Entity is not alive.");

        return new EntityRef(this, entity);
    }
}