namespace DungeonSurvivors.Engine.ECS.Entities;

internal class EntityIdFactory
{
    private EntityId _lastId = new(-1);

    public EntityId Create()
    {
        var id = _lastId.Next();
        _lastId = id;
        return id;
    }
}