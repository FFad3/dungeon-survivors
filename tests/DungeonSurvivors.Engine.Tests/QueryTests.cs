using DungeonSurvivors.Engine.Worlds2.ECS;
using DungeonSurvivors.Engine.Worlds2.ECS.Actors;

namespace DungeonSurvivors.Engine.Tests;

internal static class QueryTests
{
    private static EcsWorld NewWorld()
    {
        var world = new EcsWorld();
        world.RegisterComponent<Position>();
        world.RegisterComponent<Velocity>();
        world.RegisterComponent<PlayerTag>();
        return world;
    }

    public static void WithSingleComponent()
    {
        var world = NewWorld();
        var a = world.Create(); a.Set(new Position());
        var b = world.Create(); b.Set(new Position()); b.Set(new Velocity());
        world.Create().Set(new Velocity()); // c: Velocity only

        Check.Equal(2, world.CreateQuery().With<Position>().Count(), "two actors have Position");
        _ = a; _ = b;
    }

    public static void WithMultipleIsAnd()
    {
        var world = NewWorld();
        world.Create().Set(new Position());
        var b = world.Create(); b.Set(new Position()); b.Set(new Velocity());
        world.Create().Set(new Velocity());

        var query = world.CreateQuery().With<Position>().With<Velocity>();

        Check.Equal(1, query.Count(), "only one actor has both");
        var matched = query.Actors().Single();
        Check.Equal(b.Actor, matched.Actor, "the match is b");
    }

    public static void WithoutExcludes()
    {
        var world = NewWorld();
        var a = world.Create(); a.Set(new Position());
        var b = world.Create(); b.Set(new Position()); b.Set(new Velocity());

        var query = world.CreateQuery().With<Position>().Without<Velocity>();

        Check.Equal(1, query.Count(), "only Position-without-Velocity matches");
        Check.Equal(a.Actor, query.Actors().Single().Actor, "the match is a");
        _ = b;
    }

    public static void AnyMatchesAtLeastOne()
    {
        var world = NewWorld();
        world.Create().Set(new Position());              // no Velocity, no tag -> excluded
        var b = world.Create(); b.Set(new Velocity());   // has Velocity
        var c = world.Create(); c.Set(new PlayerTag());  // has tag

        var query = world.CreateQuery().Any<Velocity>().Any<PlayerTag>();

        Check.Equal(2, query.Count(), "Velocity OR PlayerTag matches two");
        var ids = query.Actors().Select(x => x.Actor).ToHashSet();
        Check.True(ids.Contains(b.Actor) && ids.Contains(c.Actor), "b and c matched");
    }

    public static void ForEachVisitsEachOnceAndCanMutate()
    {
        var world = NewWorld();
        var a = world.Create(); a.Set(new Position { X = 1 });
        var b = world.Create(); b.Set(new Position { X = 2 });
        var c = world.Create(); c.Set(new Position { X = 3 });

        var visited = 0;
        world.CreateQuery().With<Position>().ForEach(actor =>
        {
            visited++;
            actor.Get<Position>().X += 10; // value mutation is safe during iteration
        });

        Check.Equal(3, visited, "visited every matching entity once");
        Check.Equal(11f, a.Get<Position>().X, "a mutated");
        Check.Equal(12f, b.Get<Position>().X, "b mutated");
        Check.Equal(13f, c.Get<Position>().X, "c mutated");
    }

    public static void EmptyQueryMatchesAllLiveEntities()
    {
        var world = NewWorld();
        world.Create();                       // no components -> empty archetype
        world.Create().Set(new Position());
        world.Create().Set(new Velocity());
        world.Create().Set(new PlayerTag());

        Check.Equal(4, world.CreateQuery().Count(), "no filters matches all live entities");
    }

    public static void QueryReflectsChangesBetweenRuns()
    {
        var world = NewWorld();
        var query = world.CreateQuery().With<Position>();

        Check.Equal(0, query.Count(), "nothing matches yet");

        var a = world.Create(); a.Set(new Position());
        Check.Equal(1, query.Count(), "same query sees the new match on re-run");

        a.Remove<Position>();
        Check.Equal(0, query.Count(), "and sees the removal");
    }

    public static void TagQueryMatchesTaggedEntities()
    {
        var world = NewWorld();
        var a = world.Create(); a.Set(new Position()); a.Set(new PlayerTag());
        world.Create().Set(new Position()); // untagged

        var query = world.CreateQuery().With<PlayerTag>();

        Check.Equal(1, query.Count(), "one tagged entity");
        Check.Equal(a.Actor, query.Actors().Single().Actor, "the tagged one is a");
    }
}
