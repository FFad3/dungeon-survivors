using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Tests;

internal struct Vitality
{
    public float Value;
}

internal struct Label
{
    public int Id;
}

internal static class EntityCommandBufferTests
{
    public static void RecordedEntityDoesNotExistUntilPlayback()
    {
        var world = new World();

        world.Commands.CreateEntity().Set(new Vitality { Value = 10f });

        Check.Equal(0, Count<Vitality>(world), "The entity must not exist before playback.");

        world.PlaybackCommands();

        Check.Equal(1, Count<Vitality>(world));
    }

    public static void PlaybackAppliesEveryRecordedComponent()
    {
        var world = new World();

        world.Commands.CreateEntity()
            .Set(new Vitality { Value = 42f })
            .Set(new Label { Id = 7 });

        world.PlaybackCommands();

        var found = 0;

        foreach (var entity in world.Query().With<Vitality>().With<Label>())
        {
            Check.Approximately(42f, entity.Get<Vitality>().Value);
            Check.Equal(7, entity.Get<Label>().Id);
            found++;
        }

        Check.Equal(1, found);
    }

    public static void DestroyIsDeferredUntilPlayback()
    {
        var world = new World();
        var entity = world.CreateEntity().Set(new Vitality { Value = 1f }).Entity;

        world.Commands.Destroy(entity);

        Check.True(world.GetRef(entity).IsAlive(), "Destroy must not take effect immediately.");

        world.PlaybackCommands();

        Check.False(world.GetRef(entity).IsAlive());
    }

    /// <summary>
    /// The reason the buffer exists. Destroying straight from inside a query makes
    /// a swap-back move an unvisited entity into a slot the loop has already
    /// passed, so some of what should have died survives — with six bodies and
    /// four of them dead, one corpse walks away.
    /// </summary>
    public static void DestroyingFromInsideAQueryMissesNobody()
    {
        var world = new World();

        // Four dead, two alive, dead ones first so the swap-back lands on them.
        foreach (var value in new[] { 0f, 0f, 0f, 0f, 5f, 5f })
            world.CreateEntity().Set(new Vitality { Value = value });

        foreach (var entity in world.Query().With<Vitality>())
        {
            if (entity.Get<Vitality>().Value <= 0f)
                world.Commands.Destroy(entity.Entity);
        }

        world.PlaybackCommands();

        var survivors = 0;

        foreach (var entity in world.Query().With<Vitality>())
        {
            Check.Approximately(5f, entity.Get<Vitality>().Value, 1e-4f, "A body that should have died survived.");
            survivors++;
        }

        Check.Equal(2, survivors);
    }

    public static void SpawningFromInsideAQueryIsSafe()
    {
        var world = new World();

        for (var i = 0; i < 3; i++)
            world.CreateEntity().Set(new Vitality { Value = 1f });

        var visited = 0;

        // Every source spawns one child. The children must not be visited by the
        // loop that created them, and the loop must not be disturbed by them.
        foreach (var entity in world.Query().With<Vitality>())
        {
            visited++;
            world.Commands.CreateEntity().Set(new Vitality { Value = 2f }).Set(new Label { Id = visited });
        }

        Check.Equal(3, visited, "The spawn must not extend the iteration it happened in.");

        world.PlaybackCommands();

        Check.Equal(6, Count<Vitality>(world));
        Check.Equal(3, Count<Label>(world));
    }

    public static void DestroyingTheSameEntityTwiceIsHarmless()
    {
        var world = new World();
        var entity = world.CreateEntity().Set(new Vitality { Value = 1f }).Entity;

        world.Commands.Destroy(entity);
        world.Commands.Destroy(entity);

        world.PlaybackCommands();

        Check.False(world.GetRef(entity).IsAlive());
        Check.Equal(0, Count<Vitality>(world));
    }

    public static void PlaybackEmptiesTheBuffer()
    {
        var world = new World();

        world.Commands.CreateEntity().Set(new Vitality { Value = 1f });
        world.Commands.Destroy(world.CreateEntity().Set(new Label { Id = 1 }).Entity);

        Check.Equal(2, world.Commands.PendingCount);

        world.PlaybackCommands();

        Check.Equal(0, world.Commands.PendingCount);

        // A second playback must not replay anything.
        world.PlaybackCommands();

        Check.Equal(1, Count<Vitality>(world));
    }

    private static int Count<T>(World world) where T : struct
    {
        var count = 0;

        foreach (var _ in world.Query().With<T>())
            count++;

        return count;
    }
}
