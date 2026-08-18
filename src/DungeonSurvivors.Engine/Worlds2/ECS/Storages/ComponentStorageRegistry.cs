using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Storages;

/// <summary>
/// Holds one empty prototype column per non-tag component type and clones it (via
/// <see cref="IComponentStorage.CreateEmpty"/>) to build an archetype's columns. Prototypes are
/// registered from the generic <c>RegisterComponent&lt;T&gt;</c> entry point, so columns are
/// created with no reflection. Tag components are never registered here, so a missing prototype
/// simply means "no column".
/// </summary>
internal sealed class ComponentStorageRegistry
{
    private readonly Dictionary<ComponentId, IComponentStorage> _prototypes = new();

    public void Register<T>(ComponentId id) where T : struct
        => _prototypes[id] = new ComponentStorage<T>();

    /// <summary>A fresh empty column for the component, or null when it has no storage (a tag).</summary>
    public IComponentStorage? Create(ComponentId id)
        => _prototypes.TryGetValue(id, out var prototype) ? prototype.CreateEmpty() : null;
}
