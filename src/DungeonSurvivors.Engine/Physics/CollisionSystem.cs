using System.Numerics;
using DungeonSurvivors.Engine.ECS.Entities;
using DungeonSurvivors.Engine.ECS.Queries;
using DungeonSurvivors.Engine.Events;
using DungeonSurvivors.Engine.GameWorlds;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Physics;

public sealed class CollisionSystem : ISystem
{
    private readonly List<Body> _bodies = [];
    private Query? _query;

    public void Update(in SystemUpdateContext context)
    {
        Gather(context.GameWorld);
        Detect(context.Events);
    }

    /// Copies the colliders out of the ECS into one flat list, so the pair loop is plain
    /// array work instead of component lookups.
    private void Gather(GameWorld gameWorld)
    {
        _bodies.Clear();

        var query = _query ??= gameWorld.Query()
            .With<Transform2D>()
            .With<Collider2D>()
            .Build();

        query.ForEach((ReadOnlySpan<Entity> entities, Span<Transform2D> transforms, Span<Collider2D> colliders) =>
        {
            for (int i = 0; i < entities.Length; i++)
                _bodies.Add(new Body
                {
                    Entity = entities[i],
                    Position = transforms[i].Position,
                    Radius = colliders[i].Radius,
                });
        });
    }
    //O(n^2) for now
    private void Detect(IEventStore events)
    {
        for (int i = 0; i < _bodies.Count; i++)
        {
            var a = _bodies[i];

            for (int j = i + 1; j < _bodies.Count; j++)
            {
                var b = _bodies[j];
                var radiusSum = a.Radius + b.Radius;
                if (Vector2.DistanceSquared(a.Position, b.Position) < radiusSum * radiusSum)
                    events.Emit(new CollisionEvent(a.Entity, b.Entity));
            }
        }
    }

    private struct Body
    {
        public Entity Entity;
        public Vector2 Position;
        public float Radius;
    }
}
