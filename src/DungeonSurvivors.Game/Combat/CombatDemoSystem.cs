using System.Drawing;
using System.Numerics;
using DungeonSurvivors.Engine.Assets;
using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Rendering.Animation;
using DungeonSurvivors.Engine.Rendering.Sprites;
using DungeonSurvivors.Engine.Rendering.Cameras;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Tiles;
using DungeonSurvivors.Engine.Transforms;
using DungeonSurvivors.Engine.Worlds;
using DungeonSurvivors.Engine.Worlds.ECS.Entities;
using DungeonSurvivors.Game.Enemies;
using DungeonSurvivors.Game.Maps;
using DungeonSurvivors.Game.Player;

namespace DungeonSurvivors.Game.Combat;

/// <summary>
/// Builds the demo dungeon and restarts it when the player dies.
/// </summary>
/// <remarks>
/// The restart is here to close the loop rather than to be a real run structure:
/// fight, lose, start again — in a new dungeon, because a fresh layout is what
/// makes it a run rather than a rematch. Room clear conditions, exits and
/// progression are what this grows into; none of it is worth building before the
/// fight itself is worth having.
/// </remarks>
public sealed class CombatDemoSystem : ISystem
{
    private const int EnemyCount = 12;

    /// Enemies arrive in room-sized groups rather than spread evenly. A pack is
    /// what makes a room worth backing out of and a corridor worth standing in.
    private const int PackSize = 3;

    private const float RespawnDelay = 1.5f;
    private const float SpawnClearance = 320f;

    private readonly IMapGenerator _generator = new RoomsAndCorridorsGenerator();

    private CharacterArt _playerArt = null!;
    private CharacterArt _enemyArt = null!;

    private bool _built;
    private GeneratedMap _level;
    private Entity _map;
    private Entity _player;
    private Entity _camera;
    private float _respawnIn;

    public void Update(in SystemUpdateContext context)
    {
        var world = context.World;

        if (!_built)
        {
            Build(world, context.Assets);
            _built = true;
            return;
        }

        if (world.GetRef(_player).IsAlive())
            return;

        _respawnIn -= context.DeltaTime;

        if (_respawnIn > 0f)
            return;

        Restart(world);
    }

    private void Build(World world, IAssetManager assets)
    {
        // Cell size is the destination size: the art is authored at one world
        // unit per pixel, and the character sits inside a padded cell.
        _playerArt = new CharacterArt(
            assets.Load<SpriteAtlas>("assets/textures/warrior.atlas.json"),
            new Vector2(68f, 68f));

        _enemyArt = new CharacterArt(
            assets.Load<SpriteAtlas>("assets/textures/zombie.atlas.json"),
            new Vector2(64f, 64f));

        _level = _generator.Generate(Random.Shared.Next());

        // The map is a reference on an entity, not a field on this system: the
        // collision and render passes have to find it too, and neither of them
        // knows the demo exists.
        _map = world.CreateEntity()
            .Set(new TileMapRef { Map = _level.Map })
            .Entity;

        var start = _level.Map.ToWorldCenter(_level.Start);

        _player = SpawnPlayer(world, start);

        _camera = world.CreateEntity()
            .Set(new Transform2D { Position = start })
            .Set(new Camera2DComponent { Zoom = 1.6f })
            .Set(CameraOutputComponent.Default)
            .Set(new CameraBounds())
            .Set(CameraFollow.Of(_player))
            .Entity;

        SpawnEnemies(world, start);

        _respawnIn = RespawnDelay;
    }

    private void Restart(World world)
    {
        var commands = world.Commands;

        // Sweep whatever is left of the previous run. Buffered, because this walks
        // the very tables a destroy would reshuffle.
        foreach (var enemy in world.Query().With<EnemyTag>())
            commands.Destroy(enemy.Entity);

        foreach (var hitbox in world.Query().With<AttackHitbox>())
            commands.Destroy(hitbox.Entity);

        // A new dungeon, dropped into the component that already exists. Swapping
        // the reference is a plain write, so nothing structural happens here and
        // no pass ever sees a half-built map.
        _level = _generator.Generate(Random.Shared.Next());
        world.GetRef(_map).Get<TileMapRef>().Map = _level.Map;

        var start = _level.Map.ToWorldCenter(_level.Start);

        _player = SpawnPlayer(world, start);

        var camera = world.GetRef(_camera);
        camera.Get<CameraFollow>().Target = _player;

        // Teleported, not followed: smoothing across a fresh dungeon would fly the
        // view over half the map before the run starts.
        camera.Get<Transform2D>().Position = start;

        SpawnEnemies(world, start);

        _respawnIn = RespawnDelay;
    }

    private Entity SpawnPlayer(World world, Vector2 position)
    {
        var body = RigidBody2D.WithMass(4f);
        body.LinearDamping = 7f;

        return world.CreateEntity()
            .Set(new PlayerTag())
            .Set(new Transform2D { Position = position })
            .Set(new CircleCollider { Radius = 16f })
            .Set(new CollisionFilter
            {
                Layer = CombatLayers.Player,
                CollidesWith = CombatLayers.Enemy,
                Notifies = CombatLayers.EnemyAttack,
            })
            .Set(body)
            .Set(new MoveSpeed { Value = 190f })
            .Set(Facing.South)
            .Set(Health.Of(100f))
            .Set(new Invulnerability())
            .Set(new Stagger())
            .Set(new AttackState())
            .Set(Sword())
            .Set(new SpriteRenderer
            {
                Sprite = _playerArt.Still(Facing.South.Direction),
                Size = _playerArt.Size,
                Tint = Color.White,
                Layer = 10,
            })
            .Set(new SpriteAnimator { Speed = 1f })
            .Set(new CharacterVisual { Art = _playerArt })
            .Entity;
    }

    private void SpawnEnemies(World world, Vector2 playerPosition)
    {
        var spawned = 0;

        while (spawned < EnemyCount)
        {
            var room = PickRoom(playerPosition);
            var pack = Math.Min(PackSize, EnemyCount - spawned);

            for (var i = 0; i < pack; i++)
            {
                SpawnEnemy(world, PointIn(room));
                spawned++;
            }
        }
    }

    private void SpawnEnemy(World world, Vector2 position)
    {
        var body = RigidBody2D.WithMass(3f);
        body.LinearDamping = 8f;

        world.CreateEntity()
            .Set(new EnemyTag())
            .Set(new Transform2D { Position = position })
            .Set(new CircleCollider { Radius = 15f })
            .Set(new CollisionFilter
            {
                Layer = CombatLayers.Enemy,
                // Enemies shoulder each other and the player, which is what keeps a
                // pack from stacking into one spot.
                CollidesWith = CombatLayers.Enemy | CombatLayers.Player,
                Notifies = CombatLayers.PlayerAttack,
            })
            .Set(body)
            .Set(new MoveSpeed { Value = 88f })
            .Set(Facing.South)
            .Set(Health.Of(100f))
            .Set(new Invulnerability())
            .Set(new Stagger())
            .Set(new AttackState())
            .Set(new EnemyAi { AggroRange = 460f, AttackRange = 44f })
            .Set(Claw())
            .Set(new SpriteRenderer
            {
                Sprite = _enemyArt.Still(Facing.South.Direction),
                Size = _enemyArt.Size,
                Tint = Color.White,
                Layer = 10,
            })
            .Set(new SpriteAnimator { Speed = 1f })
            .Set(new CharacterVisual { Art = _enemyArt });
    }

    /// The player's weapon: quick, committed, and it hits hard enough that three
    /// connected swings clear an enemy.
    private static WeaponStats Sword() => new()
    {
        Windup = 0.10f,
        Active = 0.09f,
        Recovery = 0.16f,
        Cooldown = 0.05f,
        Reach = 34f,
        HitboxRadius = 26f,
        Damage = 34f,
        Knockback = 260f,
        HitInvulnerability = 0.25f,
        HitStagger = 0.18f,
        HitboxLayer = CombatLayers.PlayerAttack,
        HitboxNotifies = CombatLayers.Enemy,
    };

    /// The enemy's: a long, obvious wind-up. That telegraph is the whole fight —
    /// it is the window you are meant to see and step out of.
    private static WeaponStats Claw() => new()
    {
        Windup = 0.45f,
        Active = 0.12f,
        Recovery = 0.35f,
        Cooldown = 0.60f,
        Reach = 30f,
        HitboxRadius = 24f,
        Damage = 12f,
        Knockback = 200f,
        HitInvulnerability = 0.60f,
        HitStagger = 0.25f,
        HitboxLayer = CombatLayers.EnemyAttack,
        HitboxNotifies = CombatLayers.Player,
    };

    /// <summary>
    /// Somewhere to put a pack: a room far enough from the player that the run
    /// does not open with a claw already winding up.
    /// </summary>
    /// <remarks>
    /// Falls back to the last room placed, which is the one least likely to be the
    /// player's — rooms are carved in the order they were accepted, and the player
    /// starts in the first.
    /// </remarks>
    private GridRect PickRoom(Vector2 playerPosition)
    {
        var rooms = _level.Rooms;

        for (var attempt = 0; attempt < 32; attempt++)
        {
            var room = rooms[Random.Shared.Next(rooms.Count)];
            var center = _level.Map.ToWorldCenter(room.Center);

            if (Vector2.Distance(center, playerPosition) >= SpawnClearance)
                return room;
        }

        return rooms[^1];
    }

    /// A random cell inside a room, taken at its centre. Two enemies landing on the
    /// same cell is fine — the solver shoulders them apart on the first step.
    private Vector2 PointIn(GridRect room)
        => _level.Map.ToWorldCenter(new GridPosition(
            Random.Shared.Next(room.X, room.Right),
            Random.Shared.Next(room.Y, room.Bottom)));
}
