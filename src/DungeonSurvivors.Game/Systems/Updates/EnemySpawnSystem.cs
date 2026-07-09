using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Entities;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Owns enemy spawning. Drops a single spread-out grid formation on the first frame:
/// spacing (120px) is wider than a grid cell (64px = one diameter), so each enemy starts
/// in its own cell. That makes the broad-phase pruning visible in the debug overlay —
/// checks fall well below the brute-force n². The formation is centred on the player, so
/// the enemies then converge and the pile forms as they close in. Natural home for waves.
/// </summary>
public sealed class EnemySpawnSystem : IUpdateSystem
{
    private const int Columns = 4;
    private const int Count = 16;
    private const float Spacing = 300f;
    private const float Speed = 90f;
    private static readonly Vector2 Origin = new(-450f, -450f);

    private bool _spawned;
// NIE WKURWIAJ SIE JAK COS :D WIEM ZE TO GOWNO ALE ZAMOCKOWANE ZEBY ZOBACZYC JAK COLLIDERY DZIALAJA XD
    public void Update(World world, in UpdateContext context)
    {
        if (_spawned)
            return;

        _spawned = true;

        for (int i = 0; i < Count; i++)
        {
            var offset = new Vector2(i % Columns, i / Columns) * Spacing;
            EntityFactory.CreateEnemy(world, Origin + offset, Speed);
        }
    }
}
