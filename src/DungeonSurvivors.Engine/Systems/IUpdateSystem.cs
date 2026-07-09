using DungeonSurvivors.Engine.ECS;

namespace DungeonSurvivors.Engine.Systems;

public interface IUpdateSystem
{
    void Update(World world, in UpdateContext context);
}
