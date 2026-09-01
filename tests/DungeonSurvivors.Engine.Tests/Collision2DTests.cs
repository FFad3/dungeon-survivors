using System.Numerics;
using DungeonSurvivors.Engine.Physics;

namespace DungeonSurvivors.Engine.Tests;

/// <summary>
/// Covers <see cref="Collision2D"/>: the boundary between touching and
/// overlapping, the shape of the contact it reports, and the degenerate cases
/// that would otherwise leak NaN into the solver.
/// </summary>
internal static class Collision2DTests
{
    public static void SeparateCirclesDoNotCollide()
    {
        var hit = Collision2D.CircleVsCircle(
            Vector2.Zero, 5f,
            new Vector2(20f, 0f), 5f,
            out _);

        Check.False(hit);
    }

    /// Exactly touching is not an overlap: there is nothing to separate, and
    /// treating it as a contact would make resting bodies jitter forever.
    public static void TouchingExactlyIsNotAnOverlap()
    {
        var hit = Collision2D.CircleVsCircle(
            Vector2.Zero, 5f,
            new Vector2(10f, 0f), 5f,
            out _);

        Check.False(hit);
    }

    /// 3-4-5 triangle: distance 5, radii 5 + 5, so 5 units of overlap along (0.6, 0.8).
    public static void ReportsPenetrationAndNormalOnOverlap()
    {
        var hit = Collision2D.CircleVsCircle(
            Vector2.Zero, 5f,
            new Vector2(3f, 4f), 5f,
            out var contact);

        Check.True(hit);
        Check.Approximately(5f, contact.Penetration);
        Check.Approximately(0.6f, contact.Normal.X);
        Check.Approximately(0.8f, contact.Normal.Y);
    }

    public static void NormalIsUnitLength()
    {
        Collision2D.CircleVsCircle(
            new Vector2(-13f, 7f), 12f,
            new Vector2(2f, -4f), 9f,
            out var contact);

        Check.Approximately(1f, contact.Normal.Length());
    }

    /// The normal is directional, so swapping the operands must mirror it while
    /// leaving the depth alone. Solvers rely on this to apply a symmetric push.
    public static void SwappingOperandsFlipsTheNormal()
    {
        Collision2D.CircleVsCircle(Vector2.Zero, 5f, new Vector2(3f, 4f), 5f, out var forward);
        Collision2D.CircleVsCircle(new Vector2(3f, 4f), 5f, Vector2.Zero, 5f, out var reversed);

        Check.Approximately(forward.Penetration, reversed.Penetration);
        Check.Approximately(-forward.Normal.X, reversed.Normal.X);
        Check.Approximately(-forward.Normal.Y, reversed.Normal.Y);
    }

    /// Spawners routinely drop several entities on the same point. Normalising a
    /// zero delta yields NaN, and one NaN poisons every position it touches.
    public static void CoincidentCentersStayFinite()
    {
        var center = new Vector2(7f, 7f);

        var hit = Collision2D.CircleVsCircle(center, 3f, center, 4f, out var contact);

        Check.True(hit);
        Check.Approximately(7f, contact.Penetration);
        Check.Approximately(1f, contact.Normal.Length());
    }

    /// Falls out of the squared-space rejection: radiusSum is 0, so nothing is
    /// ever closer than "touching". Keeps colliderless probes harmless.
    public static void ZeroRadiusCirclesNeverCollide()
    {
        var hit = Collision2D.CircleVsCircle(Vector2.Zero, 0f, Vector2.Zero, 0f, out _);

        Check.False(hit);
    }

    /// The contract the separation pass is built on: split the penetration along
    /// the normal and the pair ends up exactly touching — no residue, no overshoot.
    public static void SeparatingByPenetrationLeavesThemTouching()
    {
        var a = new Vector2(10f, 10f);
        var b = new Vector2(13f, 14f);
        const float radiusA = 5f;
        const float radiusB = 5f;

        Collision2D.CircleVsCircle(a, radiusA, b, radiusB, out var contact);

        var half = contact.Normal * (contact.Penetration * 0.5f);
        a -= half;
        b += half;

        Check.Approximately(radiusA + radiusB, Vector2.Distance(a, b));
        Check.False(Collision2D.CircleVsCircle(a, radiusA, b, radiusB, out _));
    }
}
