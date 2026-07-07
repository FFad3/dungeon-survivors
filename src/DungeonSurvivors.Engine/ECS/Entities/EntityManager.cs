namespace DungeonSurvivors.Engine.ECS.Entities;

public sealed class EntityManager
{
    private readonly Stack<int> _idsPool = new();
    private readonly List<int> _generations = new();

    public Entity Create()
    {
        int id;

        if (_idsPool.Count > 0)
        {
            id = _idsPool.Pop();
        }
        else
        {
            id = _generations.Count;
            _generations.Add(0);
        }

        return new Entity(id, _generations[id]);
    }

    public void Destroy(Entity entity)
    {
        if (!IsAlive(entity))
            return;

        _generations[entity.Id]++;
        _idsPool.Push(entity.Id);
    }

    public bool IsAlive(Entity entity)
    {
        return entity.Id >= 0
               && entity.Id < _generations.Count
               && _generations[entity.Id] == entity.Generation;
    }
}