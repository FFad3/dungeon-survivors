namespace DungeonSurvivors.Engine.ECS.Entities;

internal class EntityIdPool
{
    private readonly EntityIdFactory _factory = new();
    private readonly Stack<EntityId> _stack = new();

    public EntityId Rent()
        => _stack.TryPop(out var entity)
            ? entity
            : _factory.Create();

    public void Return(EntityId entity)
    {
        _stack.Push(entity);
    }
}