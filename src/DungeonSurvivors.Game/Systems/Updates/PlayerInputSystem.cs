using DungeonSurvivors.Engine.ECS;
using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Game.Input;

namespace DungeonSurvivors.Game.Systems.Updates;

/// <summary>Maps input actions to the player's MoveInput2D.</summary>
public sealed class PlayerInputSystem : IUpdateSystem
{
    public void Update(World world, in UpdateContext context)
    {
        var direction = new InputActions(context.Input).MoveAxis;

        world.ForEach<PlayerTag, MoveInput2D>(entity =>
        {
            ref var moveInput = ref world.Get<MoveInput2D>(entity);
            moveInput.Direction = direction;
        });
    }
}
