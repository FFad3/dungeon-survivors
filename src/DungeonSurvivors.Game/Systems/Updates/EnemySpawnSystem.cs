using System.Numerics;
using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Entities;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>
/// Owns enemy spawning. For now it drops a single tightly packed formation on the
/// first frame (24px apart at radius 32, so it starts overlapping and the collision
/// system has to shove it apart). This is the natural home for timed waves later.
/// </summary>
public sealed class EnemySpawnSystem : IUpdateSystem
{
    private const int Columns = 4;
    private const int Count = 12;
    private const float Spacing = 24f;
    private const float Speed = 90f;
    private static readonly Vector2 Origin = new(220f, 150f);

    private bool _spawned;
// NIE WKURWIAJ SIE JAK COS :D WIEM ZE TO GOWNO ALE ZAMOCKOWANE ZEBY ZOBACZYC JAK COLLIDERY DZIALAJA XD
    public void Update(World world, float deltaTime)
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
