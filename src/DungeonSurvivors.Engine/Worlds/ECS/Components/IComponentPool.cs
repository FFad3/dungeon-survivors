using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS.Components;

internal interface IComponentPool
{
    int Count { get; }
    ReadOnlySpan<Actor> Entities { get; }
    bool Has(Actor actor);
    bool Remove(Actor actor);
    Actor EntityAt(int index);
}