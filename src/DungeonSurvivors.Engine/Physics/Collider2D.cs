using DungeonSurvivors.Engine.ECS.Components;
using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.Physics;

public struct Collider2D : IComponent
{
    public float Radius;
}

public readonly record struct CollisionEvent(Entity A, Entity B);
