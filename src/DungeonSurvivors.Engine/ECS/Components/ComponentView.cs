using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

public readonly ref struct ComponentView<T>(ReadOnlySpan<Entity> entities, Span<T> components)
    where T : struct
{
    private readonly ReadOnlySpan<Entity> _entities = entities;
    private readonly Span<T> _components = components;

    public int Count => _components.Length;

    public Entity EntityAt(int index)
    {
        return _entities[index];
    }

    public ref T ComponentAt(int index)
    {
        return ref _components[index];
    }

    public ReadOnlySpan<Entity> Entities => _entities;
    public Span<T> Components => _components;
}