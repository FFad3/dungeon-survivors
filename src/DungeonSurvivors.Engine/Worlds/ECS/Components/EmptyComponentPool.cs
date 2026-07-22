using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal sealed class EmptyComponentPool : IComponentPool
{
    public static readonly EmptyComponentPool Instance = new();

    private EmptyComponentPool()
    {
    }

    public int Count => 0;

    public ReadOnlySpan<Actor> Actors => ReadOnlySpan<Actor>.Empty;

    public bool Has(Actor actor) => false;

    public bool Remove(Actor actor) => false;
}