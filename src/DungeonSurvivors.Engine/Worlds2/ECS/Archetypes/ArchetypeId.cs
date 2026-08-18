namespace DungeonSurvivors.Engine.Worlds2.ECS.Archetypes;

/// <summary>
/// Dense integer handle for an archetype. Acts as the compact key stored per entity
/// (in <c>ActorLocation</c>) and as the node/edge key in the archetype transition graph.
/// The archetype's real identity is its component mask; this id just fronts it.
/// </summary>
internal readonly record struct ArchetypeId(int Value)
{
    /// <summary>The archetype with no components — an entity's initial location.</summary>
    public static readonly ArchetypeId Empty = new(0);

    public override string ToString() => $"Archetype({Value})";
}
