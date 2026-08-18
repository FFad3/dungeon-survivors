using DungeonSurvivors.Engine.Worlds2.ECS;
using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Tests;

internal static class EcsWorldTests
{
    private static EcsWorld NewWorld()
    {
        var world = new EcsWorld();
        world.RegisterComponent<Position>();
        world.RegisterComponent<Velocity>();
        world.RegisterComponent<PlayerTag>();
        return world;
    }

    public static void SetOverwriteIsInPlaceNoMove()
    {
        var world = NewWorld();
        var a = world.Create();
        a.Set(new Position { X = 10 });
        a.Set(new Velocity { X = 1 });

        var archetypesBefore = world.Archetypes.Count;
        var locationBefore = world.Actors.GetLocation(a.Actor);

        a.Set(new Position { X = 99 }); // overwrite existing component

        Check.Equal(99f, a.Get<Position>().X, "value overwritten");
        Check.Equal(1f, a.Get<Velocity>().X, "sibling component untouched");
        Check.Equal(archetypesBefore, world.Archetypes.Count, "no new archetype created");

        var locationAfter = world.Actors.GetLocation(a.Actor);
        Check.True(ReferenceEquals(locationBefore.Archetype, locationAfter.Archetype), "same archetype (no move)");
        Check.Equal(locationBefore.Index, locationAfter.Index, "same row (no move)");
    }

    public static void StaleHandleRejectedAfterIdReuse()
    {
        var world = NewWorld();

        var a = world.Create();
        a.Set(new Position { X = 5 });
        var staleActor = a.Actor;

        world.Destroy(a.Actor);
        var reused = world.Create(); // pops the freed id, bumps generation

        Check.Equal(staleActor.Id, reused.Actor.Id, "id was reused");
        Check.False(staleActor.Generation == reused.Actor.Generation, "generation differs");

        Check.False(world.IsAlive(staleActor), "stale handle is not alive");
        Check.True(world.IsAlive(reused.Actor), "reused handle is alive");

        Check.Throws<InvalidOperationException>(() => world.Get<Position>(staleActor), "Get on stale throws");
        Check.Throws<InvalidOperationException>(() => world.Set(staleActor, new Position { X = 1 }), "Set on stale throws");
        Check.Throws<InvalidOperationException>(() => world.Remove<Position>(staleActor), "Remove on stale throws");

        // Destroy on a stale handle is a tolerated no-op, not an exception.
        world.Destroy(staleActor);
    }

    public static void HasWithValueOverload()
    {
        var world = NewWorld();
        var a = world.Create();
        a.Set(new Position { X = 10, Y = 20 });

        Check.True(a.Has(new Position { X = 10, Y = 20 }), "matches equal value");
        Check.False(a.Has(new Position { X = 10, Y = 21 }), "rejects different value");
        Check.False(a.Has(new Velocity { X = 0 }), "false when component absent");

        a.Set(new PlayerTag());
        Check.True(a.Has(new PlayerTag()), "tag: presence is enough for value overload");
    }

    public static void CapacityGrowthBeyondInitial()
    {
        var world = NewWorld();
        const int count = 50; // > DenseArray initial capacity of 16

        var actors = new ActorHandle[count];
        for (var i = 0; i < count; i++)
        {
            var actor = world.Create();
            actor.Set(new Position { X = i });
            actors[i] = new ActorHandle(actor);
        }

        for (var i = 0; i < count; i++)
            Check.Equal((float)i, actors[i].Ref.Get<Position>().X, $"actor {i} value survived column growth");
    }

    public static void RemoveAbsentComponentIsNoOp()
    {
        var world = NewWorld();
        var a = world.Create();
        a.Set(new Position { X = 7 });

        var archetypesBefore = world.Archetypes.Count;
        var locationBefore = world.Actors.GetLocation(a.Actor);

        a.Remove<Velocity>(); // not present — must be a no-op

        Check.True(a.Has<Position>(), "Position retained");
        Check.False(a.Has<Velocity>(), "still no Velocity");
        Check.Equal(archetypesBefore, world.Archetypes.Count, "no archetype churn");
        Check.True(ReferenceEquals(locationBefore.Archetype, world.Actors.GetLocation(a.Actor).Archetype), "no move");
    }

    // Small holder so the captured ActorRef survives in the array without boxing surprises.
    private readonly struct ActorHandle(DungeonSurvivors.Engine.Worlds2.ECS.Actors.ActorRef actorRef)
    {
        public DungeonSurvivors.Engine.Worlds2.ECS.Actors.ActorRef Ref { get; } = actorRef;
    }
}
