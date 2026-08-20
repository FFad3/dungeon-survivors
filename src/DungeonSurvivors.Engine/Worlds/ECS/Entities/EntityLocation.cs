using DungeonSurvivors.Engine.Worlds.ECS.Archetypes;

namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

internal readonly record struct EntityLocation(
    Archetype Archetype,
    int Row)
{
    public static EntityLocation Create(Archetype archetype, int row) => new(archetype, row);
    public static EntityLocation Unassigned => default;
}