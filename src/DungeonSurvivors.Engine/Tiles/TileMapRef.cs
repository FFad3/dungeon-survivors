using DungeonSurvivors.Engine.Worlds;

namespace DungeonSurvivors.Engine.Tiles;

/// <summary>
/// The world's current tile map, hung on an entity so systems can find it.
/// </summary>
/// <remarks>
/// There is no singleton storage on this world yet, so the map travels the way
/// shared art does (see the game's <c>CharacterVisual</c>): a reference inside a
/// component on one entity. Holding the reference rather than the data also means
/// a new run can swap in a freshly generated map by assigning this field —
/// no entity is created or destroyed, so nothing structural happens mid-frame.
/// </remarks>
public struct TileMapRef
{
    public TileMap Map;

    /// <summary>
    /// Finds the map, if the world has one.
    /// </summary>
    /// <remarks>
    /// A query per lookup, which is the same cost <c>EnemyAiSystem</c> pays to find
    /// the player. Systems call this once per frame, not once per entity.
    /// </remarks>
    public static bool TryFind(World world, out TileMap map)
    {
        foreach (var entity in world.Query().With<TileMapRef>())
        {
            var candidate = entity.Get<TileMapRef>().Map;

            if (candidate is null)
                continue;

            map = candidate;
            return true;
        }

        map = null!;
        return false;
    }
}
