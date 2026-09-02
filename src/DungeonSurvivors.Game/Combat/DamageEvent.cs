using System.Numerics;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Announces that damage was dealt. A notification, not the mechanism — the hit
/// system has already applied it by the time this is readable.
/// </summary>
/// <remarks>
/// Kept as an event so audio, hit flashes and floating numbers can react without
/// any of them being wired into combat. Routing the damage itself through the
/// event stream would cost another frame of latency for nothing.
/// </remarks>
public readonly record struct DamageEvent(
    Entity Target,
    Entity Source,
    float Amount,
    Vector2 Point,
    bool Lethal);
