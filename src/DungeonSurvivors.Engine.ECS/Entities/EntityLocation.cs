using DungeonSurvivors.Engine.ECS.Archetypes;

namespace DungeonSurvivors.Engine.ECS.Entities;

public readonly record struct EntityLocation(ArchetypeId ArchetypeId, int Row)
{
    public static EntityLocation Unassigned => new(default, -1);
}