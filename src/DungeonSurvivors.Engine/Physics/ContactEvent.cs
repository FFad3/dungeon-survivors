using System.Numerics;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Engine.Physics;

public readonly record struct ContactEvent(
    Entity A,
    Entity B,
    Vector2 Point,
    Vector2 Normal,
    float Penetration);
