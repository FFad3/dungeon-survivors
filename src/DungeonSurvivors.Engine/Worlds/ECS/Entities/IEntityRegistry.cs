namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

public interface IEntityRegistry
{
    int Count { get; }
    Entity Create();
    bool Destroy(Entity entity);
    bool IsAlive(Entity entity);
}