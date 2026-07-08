using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.ECS.Events;

namespace DungeonSurvivors.Engine.ECS;

public sealed class World
{
    private readonly ComponentManager _componentManager = new();
    private readonly EntityManager _entityManager = new();
    private readonly EventManager _eventManager = new();
    private readonly QueryManager _queryManager;


    public World()
    {
        _queryManager = new QueryManager(_componentManager);
    }

    public IEntityBuilder NewEntity()
    {
        var instance = _entityManager.Create();
        return new EntityBuilder(instance, _componentManager);
    }

    public void Destroy(Entity entity)
    {
        if (!_entityManager.IsAlive(entity))
            return;

        _componentManager.RemoveAll(entity);
        _entityManager.Destroy(entity);
    }

    public bool Has<T>(Entity entity) where T : struct
    {
        if (!_entityManager.IsAlive(entity))
            return false;

        return _componentManager.Has<T>(entity);
    }

    public ref T Get<T>(Entity entity) where T : struct
    {
        EnsureAlive(entity);
        return ref _componentManager.Get<T>(entity);
    }

    public void Remove<T>(Entity entity) where T : struct
    {
        if (!_entityManager.IsAlive(entity))
            return;

        _componentManager.Remove<T>(entity);
    }

    private void EnsureAlive(Entity entity)
    {
        if (!_entityManager.IsAlive(entity))
            throw new InvalidOperationException(
                $"Entity {entity} is not alive."
            );
    }

    #region Fast access

    /// Contiguous view over every entity that has <typeparamref name="T"/> — iterate this
    /// instead of Query when you want dense, allocation-free access to one component.
    public ComponentView<T> View<T>() where T : struct => _componentManager.View<T>();

    /// A reusable handle to <typeparamref name="T"/>'s storage, resolved once, for cheap
    /// per-entity <c>Has</c>/<c>Get</c> inside a loop.
    public ComponentLookup<T> Lookup<T>() where T : struct => _componentManager.Lookup<T>();

    #endregion

    #region Events

    public void Emit<T>(T @event)
        where T : struct
    {
        _eventManager.Emit(@event);
    }

    public ReadOnlySpan<T> Events<T>()
        where T : struct
    {
        return _eventManager.Events<T>();
    }

    public void CommitEvents() => _eventManager.Commit();

    #endregion

    #region Foreach

    public void ForEach<T1>(Action<Entity> action)
        where T1 : struct
    {
        foreach (var entity in Query<T1>())
            action(entity);
    }

    public void ForEach<T1, T2>(Action<Entity> action)
        where T1 : struct
        where T2 : struct
    {
        foreach (var entity in Query<T1, T2>())
            action(entity);
    }

    public void ForEach<T1, T2, T3>(Action<Entity> action)
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        foreach (var entity in Query<T1, T2, T3>())
            action(entity);
    }

    public void ForEach<T1, T2, T3, T4>(Action<Entity> action)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
    {
        foreach (var entity in Query<T1, T2, T3, T4>())
            action(entity);
    }

    #endregion

    #region Query

    public IEnumerable<Entity> Query<T1>()
        where T1 : struct
        => _queryManager.With<T1>();

    public IEnumerable<Entity> Query<T1, T2>()
        where T1 : struct
        where T2 : struct
        => _queryManager.With<T1, T2>();

    public IEnumerable<Entity> Query<T1, T2, T3>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        => _queryManager.With<T1, T2, T3>();

    public IEnumerable<Entity> Query<T1, T2, T3, T4>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
        => _queryManager.With<T1, T2, T3, T4>();

    #endregion
}