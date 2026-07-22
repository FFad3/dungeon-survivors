namespace DungeonSurvivors.Engine.Systems;

public interface ISystem
{
    void Update(in SystemUpdateContext context);
}
