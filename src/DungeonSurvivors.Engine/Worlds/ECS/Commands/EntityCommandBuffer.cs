using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Worlds.ECS.Commands;

/// <summary>
/// Records entity creation and destruction so they can be applied later, at a
/// point where nothing is iterating.
/// </summary>
/// <remarks>
/// Creating or destroying an entity moves rows between archetype tables, and a
/// running query holds spans straight into those tables. Mutating mid-iteration
/// makes a swap-back move an unvisited entity into a slot the loop has already
/// passed, so entities get skipped — the classic "one of the two corpses
/// survived" bug. Buffering the intent and replaying it between stages removes
/// the hazard without every system having to reason about it.
///
/// Only structural changes need this. Writing a value into a component an entity
/// already has does not move anything and stays safe inside a query.
///
/// Component values are held in per-type lists, so recording a command does not
/// box and the lists are reused frame to frame.
/// </remarks>
public sealed class EntityCommandBuffer
{
    private readonly Dictionary<Type, IPendingColumn> _columnsByType = new();
    private readonly List<IPendingColumn> _columns = [];
    private readonly List<Entity> _destroys = [];

    private Entity[] _created = [];
    private int _createCount;

    /// <summary>Commands recorded and not yet played back.</summary>
    public int PendingCount => _createCount + _destroys.Count;

    /// <summary>
    /// Reserves an entity to be created at playback. Components are attached to
    /// the returned handle; the entity itself does not exist until then.
    /// </summary>
    public DeferredEntity CreateEntity() => new(this, _createCount++);

    /// <summary>
    /// Marks an entity for destruction. Destroying the same entity twice, or one
    /// that is already gone, is harmless.
    /// </summary>
    public void Destroy(Entity entity) => _destroys.Add(entity);

    internal void Record<T>(int slot, in T component) where T : struct
    {
        if (!_columnsByType.TryGetValue(typeof(T), out var column))
        {
            column = new PendingColumn<T>();
            _columnsByType.Add(typeof(T), column);
            _columns.Add(column);
        }

        ((PendingColumn<T>)column).Add(slot, component);
    }

    /// <summary>Applies every recorded command and empties the buffer.</summary>
    internal void Playback(World world)
    {
        if (_createCount > 0)
        {
            if (_created.Length < _createCount)
                _created = new Entity[Math.Max(_createCount, _created.Length * 2)];

            for (var slot = 0; slot < _createCount; slot++)
                _created[slot] = world.CreateEntity().Entity;

            foreach (var column in _columns)
                column.Apply(world, _created);
        }

        // Destruction runs last: an entity created and destroyed in the same
        // stage still gets built first, so the two commands cannot cross.
        foreach (var entity in _destroys)
            world.GetRef(entity).Destroy();

        Clear();
    }

    private void Clear()
    {
        _createCount = 0;
        _destroys.Clear();

        foreach (var column in _columns)
            column.Clear();
    }

    private interface IPendingColumn
    {
        void Apply(World world, Entity[] created);
        void Clear();
    }

    /// One list per component type, so a recorded value keeps its type and never
    /// goes through object.
    private sealed class PendingColumn<T> : IPendingColumn where T : struct
    {
        private readonly List<(int Slot, T Value)> _items = [];

        public void Add(int slot, in T value) => _items.Add((slot, value));

        public void Apply(World world, Entity[] created)
        {
            foreach (var (slot, value) in _items)
                world.GetRef(created[slot]).Set(value);
        }

        public void Clear() => _items.Clear();
    }
}

/// <summary>
/// Handle to an entity that has been recorded for creation but does not exist
/// yet. Components set on it are applied when the buffer is played back.
/// </summary>
public readonly struct DeferredEntity
{
    private readonly EntityCommandBuffer _buffer;
    private readonly int _slot;

    internal DeferredEntity(EntityCommandBuffer buffer, int slot)
    {
        _buffer = buffer;
        _slot = slot;
    }

    public DeferredEntity Set<T>(in T component) where T : struct
    {
        _buffer.Record(_slot, component);
        return this;
    }
}
