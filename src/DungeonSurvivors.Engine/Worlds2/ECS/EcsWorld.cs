using System.Reflection;
using DungeonSurvivors.Engine.Worlds2.ECS.Actors;
using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;
using DungeonSurvivors.Engine.Worlds2.ECS.Queries;
using DungeonSurvivors.Engine.Worlds2.ECS.Storages;

namespace DungeonSurvivors.Engine.Worlds2.ECS;

/// <summary>
/// The ECS facade. Ties the entity slot-map (<see cref="ActorRegistry"/>), the component
/// metadata registry, and the archetype store together, and implements entity lifecycle,
/// component access, and query creation. Component add/remove is a structural move of the
/// entity's row from one archetype to another. An entity's location holds a direct reference to
/// its archetype, so reads never need a registry lookup.
/// </summary>
public sealed class EcsWorld
{
    private readonly ActorRegistry _actors = new();
    private readonly ComponentTypeRegistry _components = new();
    private readonly ComponentStorageRegistry _storages = new();
    private readonly ArchetypeRegistry _archetypes;

    public EcsWorld()
    {
        _archetypes = new ArchetypeRegistry(_storages);
    }

    internal ActorRegistry Actors => _actors;
    internal ComponentTypeRegistry Components => _components;
    internal ArchetypeRegistry Archetypes => _archetypes;

    // ---- registration ----------------------------------------------------

    /// <summary>
    /// Registers a component type. The stable save key comes from its [Component] attribute;
    /// usage is supplied explicitly at registration.
    /// </summary>
    public void RegisterComponent<T>(ComponentUsage usage = ComponentUsage.None) where T : struct
    {
        var attribute = typeof(T).GetCustomAttribute<ComponentAttribute>()
            ?? throw new InvalidOperationException($"Component type '{typeof(T)}' is missing [Component].");

        _components.Register(typeof(T), new ComponentTypeKey(attribute.Key), usage);

        // Non-tag components get a storage prototype (cloned per archetype). Tags carry only a
        // signature bit, so they are intentionally left without one.
        if (!IsTag(typeof(T)))
            _storages.Register<T>(_components.Get<T>().Id);
    }

    private static bool IsTag(Type type) =>
        type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Length == 0;

    // ---- lifecycle -------------------------------------------------------

    /// <summary>Creates a new actor in the empty archetype.</summary>
    public ActorRef Create()
    {
        var actor = _actors.Create();
        var archetype = _archetypes.Empty;
        var row = archetype.Add(actor);

        _actors.SetLocation(actor, new ActorLocation { Archetype = archetype, Index = row });

        return new ActorRef(this, actor);
    }

    public bool IsAlive(Actor actor) => _actors.IsAlive(actor);

    public void Destroy(Actor actor)
    {
        if (!_actors.IsAlive(actor))
            return;

        var location = _actors.GetLocation(actor);
        var archetype = location.Archetype!;

        var removal = archetype.RemoveSwapBack(location.Index);
        if (removal.Moved)
            PatchRowIndex(removal.MovedActor, location.Index);

        _actors.Destroy(actor);
    }

    // ---- components ------------------------------------------------------

    public bool Has<T>(Actor actor) where T : struct
    {
        var (archetype, _) = Locate(actor);
        return archetype.Has(IdOf<T>());
    }

    /// <summary>True when the actor has component <typeparamref name="T"/> and it equals <paramref name="component"/>.</summary>
    public bool Has<T>(Actor actor, in T component) where T : struct
    {
        var (archetype, row) = Locate(actor);

        if (!archetype.Has(IdOf<T>()))
            return false;

        if (!archetype.HasColumn(typeof(T))) // tag component: presence is the whole story
            return true;

        ref var stored = ref ((IComponentStorage<T>)archetype.Storage(typeof(T))).Get(row);
        return EqualityComparer<T>.Default.Equals(stored, component);
    }

    /// <summary>Reference to the actor's component. Invalidated by any subsequent structural change.</summary>
    public ref T Get<T>(Actor actor) where T : struct
    {
        var (archetype, row) = Locate(actor);

        if (!archetype.HasColumn(typeof(T)))
            throw new InvalidOperationException($"{actor} has no component '{typeof(T)}'.");

        return ref ((IComponentStorage<T>)archetype.Storage(typeof(T))).Get(row);
    }

    /// <summary>Sets the component, moving the actor to a new archetype if <typeparamref name="T"/> is newly added.</summary>
    public void Set<T>(Actor actor, in T component) where T : struct
    {
        var id = IdOf<T>();
        var location = _actors.GetLocation(actor);
        var source = location.Archetype!;

        if (source.Has(id))
        {
            // Already present: overwrite in place (no-op for a tag, which has no column).
            if (source.HasColumn(typeof(T)))
                ((IComponentStorage<T>)source.Storage(typeof(T))).Get(location.Index) = component;
            return;
        }

        // Newly added: move the row to the archetype that also has T.
        var destination = ResolveAddTransition(source, id);
        var destinationRow = source.CopyRowTo(destination, location.Index);

        if (destination.HasColumn(typeof(T)))
            ((IComponentStorage<T>)destination.Storage(typeof(T))).Get(destinationRow) = component;

        RemoveSourceRow(actor, source, location.Index, destination, destinationRow);
    }

    public void Remove<T>(Actor actor) where T : struct
    {
        var id = IdOf<T>();
        var location = _actors.GetLocation(actor);
        var source = location.Archetype!;

        if (!source.Has(id))
            return;

        var destination = ResolveRemoveTransition(source, id);
        var destinationRow = source.CopyRowTo(destination, location.Index);

        RemoveSourceRow(actor, source, location.Index, destination, destinationRow);
    }

    // ---- queries ---------------------------------------------------------

    public Query CreateQuery() => new(this);

    // ---- internals -------------------------------------------------------

    private ComponentId IdOf<T>() where T : struct => _components.Get<T>().Id;

    private (Archetype archetype, int row) Locate(Actor actor)
    {
        var location = _actors.GetLocation(actor);
        return (location.Archetype!, location.Index);
    }

    /// <summary>Removes the actor's old row from <paramref name="source"/> and points it at the destination row.</summary>
    private void RemoveSourceRow(Actor actor, Archetype source, int sourceRow, Archetype destination, int destinationRow)
    {
        var removal = source.RemoveSwapBack(sourceRow);
        if (removal.Moved)
            PatchRowIndex(removal.MovedActor, sourceRow);

        _actors.SetLocation(actor, new ActorLocation { Archetype = destination, Index = destinationRow });
    }

    /// <summary>Rewrites the row index of an actor that was swapped into a freed slot, keeping its archetype.</summary>
    private void PatchRowIndex(Actor actor, int newRow)
    {
        var location = _actors.GetLocation(actor);
        location.Index = newRow;
        _actors.SetLocation(actor, location);
    }

    private Archetype ResolveAddTransition(Archetype source, ComponentId component)
    {
        if (source.TryGetAddEdge(component, out var destination))
            return destination;

        destination = _archetypes.GetOrCreate(source.Signature.With(component));
        source.SetAddEdge(component, destination);
        destination.SetRemoveEdge(component, source);
        return destination;
    }

    private Archetype ResolveRemoveTransition(Archetype source, ComponentId component)
    {
        if (source.TryGetRemoveEdge(component, out var destination))
            return destination;

        destination = _archetypes.GetOrCreate(source.Signature.Without(component));
        source.SetRemoveEdge(component, destination);
        destination.SetAddEdge(component, source);
        return destination;
    }
}
