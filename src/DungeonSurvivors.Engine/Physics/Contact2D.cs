using System.Numerics;

namespace DungeonSurvivors.Engine.Physics;

public readonly record struct Contact2D(Vector2 Normal, float Penetration);
