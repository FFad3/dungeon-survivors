namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

public interface IActorRegistry
{
    int Count { get; }
    Actor Create();
    bool Destroy(Actor actor);
    bool IsAlive(Actor actor);
}