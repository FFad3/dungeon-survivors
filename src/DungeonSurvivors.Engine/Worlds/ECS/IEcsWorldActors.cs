using DungeonSurvivors.Engine.Worlds.ECS.Actors;

namespace DungeonSurvivors.Engine.Worlds.ECS;

public interface IEcsWorldActors
{
    ActorBuilder CreateActor();
    bool IsAlive(Actor actor);
    bool DestroyActor(Actor actor);
}