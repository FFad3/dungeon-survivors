using DungeonSurvivors.Engine.Systems;
using DungeonSurvivors.Engine.Transforms;

namespace DungeonSurvivors.Engine.Physics;

public sealed class RigidBodyIntegrationSystem : ISystem
{
    public void Update(in SystemUpdateContext context)
    {
        var deltaTime = context.DeltaTime;

        context.World.Query()
            .With<Transform2D>()
            .With<RigidBody2D>()
            .ForEach((ref Transform2D transform, ref RigidBody2D body) =>
            {
                if (body.LinearDamping > 0f)
                    body.Velocity *= MathF.Exp(-body.LinearDamping * deltaTime);

                transform.Position += body.Velocity * deltaTime;
            });
    }
}
