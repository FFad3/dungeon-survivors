using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Actors;

internal struct ActorLocation
{
    public ArchetypeId ArchetypeId;
    public int Index;

    public static readonly ActorLocation Unassigned = new()
    {
        ArchetypeId = ArchetypeId.Empty,
        Index = -1,
    };
}