using DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Actors;

internal struct ActorLocation
{
    public Archetype? Archetype;
    public int Index;

    public static readonly ActorLocation Unassigned = new()
    {
        Archetype = null,
        Index = -1,
    };
}
