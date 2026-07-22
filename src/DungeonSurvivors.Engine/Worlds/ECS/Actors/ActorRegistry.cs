namespace DungeonSurvivors.Engine.Worlds.ECS.Actors;

internal sealed class ActorRegistry
{
    private readonly Stack<int> _idsPool = new();
    private readonly List<int> _generations = new();
    private readonly List<bool> _alive = new();
    public int Count { get; private set; }

    public Actor Create()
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
        return new Actor(id, _generations[id]);
    }

    public bool Destroy(Actor actor)
    {
        if (!IsAlive(actor))
            return false;

        _alive[actor.Id] = false;
        _generations[actor.Id]++;
        _idsPool.Push(actor.Id);
        Count--;

        return true;
    }

    public bool IsAlive(Actor actor)
        => actor.Id >= 0
           && actor.Id < _generations.Count
           && _alive[actor.Id]
           && _generations[actor.Id] == actor.Generation;
}