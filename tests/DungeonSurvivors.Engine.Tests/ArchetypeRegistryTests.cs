using DungeonSurvivors.Engine.Worlds2.ECS;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Tests;

internal static class ArchetypeRegistryTests
{
    private static EcsWorld NewWorld()
    {
        var world = new EcsWorld();
        world.RegisterComponent<Position>();
        world.RegisterComponent<Velocity>();
        world.RegisterComponent<PlayerTag>();
        return world;
    }

    public static void EmptyArchetypeExists()
    {
        var world = new EcsWorld();

        Check.Equal(1, world.Archetypes.Count, "only the empty archetype exists initially");
        Check.True(world.Archetypes.Empty.Signature.Equals(default), "empty archetype has the empty signature");
        Check.Equal(0, world.Archetypes.Empty.Count, "empty archetype has no rows");
    }

    public static void GetOrCreateReturnsSameInstanceForSameSignature()
    {
        var world = NewWorld();
        var position = world.Components.Get<Position>().Id;

        var signature = default(ComponentSignature).With(position);

        var first = world.Archetypes.GetOrCreate(signature);
        var countAfterFirst = world.Archetypes.Count;
        var second = world.Archetypes.GetOrCreate(signature);

        Check.True(ReferenceEquals(first, second), "same signature yields the same archetype instance");
        Check.Equal(countAfterFirst, world.Archetypes.Count, "second GetOrCreate creates nothing new");
    }

    public static void MatchingFiltersByAllAnyNone()
    {
        var world = NewWorld();
        var position = world.Components.Get<Position>().Id;
        var velocity = world.Components.Get<Velocity>().Id;
        var player = world.Components.Get<PlayerTag>().Id;

        // Three archetypes: {Position,Velocity}, {Position}, {Position,PlayerTag}.
        var e1 = world.Create(); e1.Set(new Position()); e1.Set(new Velocity());
        var e2 = world.Create(); e2.Set(new Position());
        var e3 = world.Create(); e3.Set(new Position()); e3.Set(new PlayerTag());

        var withPosition = default(ComponentSignature).With(position);
        var withVelocity = default(ComponentSignature).With(velocity);
        var velocityOrPlayer = default(ComponentSignature).With(velocity).With(player);

        // all = Position -> all three archetypes.
        Check.Equal(3, world.Archetypes.Matching(withPosition, default, default).Count(), "all Position -> 3");

        // all = Position, none = Velocity -> excludes {Position,Velocity}.
        Check.Equal(2, world.Archetypes.Matching(withPosition, default, withVelocity).Count(), "Position without Velocity -> 2");

        // any = Velocity|PlayerTag -> {Position,Velocity} and {Position,PlayerTag}.
        Check.Equal(2, world.Archetypes.Matching(default, velocityOrPlayer, default).Count(), "any Velocity/Player -> 2");
    }
}
