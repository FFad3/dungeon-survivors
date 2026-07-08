using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

/// <summary>
/// Cached handle to a single component storage. Resolving the storage once — instead of
/// a type-keyed dictionary lookup on every <c>world.Get</c>/<c>world.Has</c> — makes
/// per-entity random access cheap inside a hot loop. Grab it before the loop, then use
/// <see cref="Has"/>/<see cref="Get"/>/<see cref="TryGet"/> per entity.
/// </summary>
public readonly struct ComponentLookup<T> where T : struct
{
    private readonly IComponentStorage<T>? _storage;

    internal ComponentLookup(IComponentStorage<T>? storage) => _storage = storage;

    /// True if the storage exists at all (i.e. any entity has ever had this component).
    public bool Exists => _storage is not null;

    public bool Has(Entity entity) => _storage is not null && _storage.Has(entity);

    /// Throws if the entity lacks the component — guard with <see cref="Has"/> first.
    public ref T Get(Entity entity) => ref _storage!.Get(entity);

    public bool TryGet(Entity entity, out T value)
    {
        if (_storage is not null && _storage.Has(entity))
        {
            value = _storage.Get(entity);
            return true;
        }

        value = default;
        return false;
    }
}
