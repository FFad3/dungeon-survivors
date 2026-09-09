namespace DungeonSurvivors.Engine.ECS.Entities;

internal struct EntityRecord(Generation generation, bool isAlive, EntityLocation location)
{
    public Generation Generation = generation;
    public EntityLocation Location = location;
    public bool IsAlive = isAlive;

    public void Deactivate()
    {
        Generation = Generation.Next();
        Location = EntityLocation.Unassigned;
        IsAlive = false;
    }
}