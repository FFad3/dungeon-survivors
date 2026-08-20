using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Entities;

internal readonly record struct EntityLocation(
    Archetype Archetype,
    int Row)
{
    public static EntityLocation Create(Archetype archetype, int row) => new(archetype, row);
    public static EntityLocation Unassigned => default;
}