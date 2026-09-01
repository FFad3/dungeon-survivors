using System.Numerics;

namespace DungeonSurvivors.Engine.Physics;

/// <summary>
/// Narrow-phase overlap tests: given two shapes, is there a contact and what
/// does it look like.
/// </summary>
/// <remarks>
/// Pure functions over world-space geometry. They know nothing about entities,
/// components or the world, so they stay verifiable in isolation and work with
/// any pair source — brute force today, a spatial structure later.
/// </remarks>
public static class Collision2D
{
    /// <summary>
    /// Squared distance below which two centers count as coincident. Normalising
    /// a delta that short produces noise or NaN, so the tie is broken along a
    /// fixed axis instead.
    /// </summary>
    private const float CoincidentDistanceSquared = 1e-8f;
    
    public static bool CircleVsCircle(
        in Vector2 centerA,
        float radiusA,
        in Vector2 centerB,
        float radiusB,
        out Contact2D contact)
    {
        var delta = centerB - centerA;
        var radiusSum = radiusA + radiusB;
        var distanceSquared = delta.LengthSquared();
        
        if (distanceSquared >= radiusSum * radiusSum)
        {
            contact = default;
            return false;
        }

        if (distanceSquared < CoincidentDistanceSquared)
        {
            contact = new Contact2D(Vector2.UnitX, radiusSum);
            return true;
        }

        var distance = MathF.Sqrt(distanceSquared);

        contact = new Contact2D(delta / distance, radiusSum - distance);
        return true;
    }
}
