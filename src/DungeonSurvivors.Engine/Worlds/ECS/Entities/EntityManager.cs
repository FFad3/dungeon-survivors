namespace DungeonSurvivors.Engine.Worlds.ECS.Entities;

internal sealed class EntityManager
{
    private readonly Stack<int> _idsPool = new();
    private readonly List<int> _generations = new();
    private readonly List<bool> _alive = new();
    public int Count { get; private set; }

    public Entity Create()
    {
        int id;

        if (_idsPool.Count > 0)
        {
            id = _idsPool.Pop();
            _alive[id] = true;
        }
        else
        {
            id = _generations.Count;
            _alive.Add(true);
            _generations.Add(0);
        }

        Count++;
        return new Entity(id, _generations[id]);
    }

    public bool Destroy(Entity entity)
    {
        if (!IsAlive(entity))
            return false;

        _alive[entity.Id] = false;
        _generations[entity.Id]++;
        _idsPool.Push(entity.Id);
        Count--;

        return true;
    }

    public bool IsAlive(Entity entity)
        => entity.Id >= 0
           && entity.Id < _generations.Count
           && _alive[entity.Id]
           && _generations[entity.Id] == entity.Generation;
}