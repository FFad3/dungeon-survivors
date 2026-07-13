using DungeonSurvivors.Engine.Worlds.ECS;
using DungeonSurvivors.Engine.Worlds.Events;

namespace DungeonSurvivors.Engine.Worlds;

public interface IWorld
{
    IWorldEvents Events { get; }
    IEcsContext Ecs { get; }
}