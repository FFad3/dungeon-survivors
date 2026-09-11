namespace DungeonSurvivors.Engine.ECS;

public class CommandBuffer
{
    private readonly List<Action<World>> _commands = new();
    public void Enqueue(Action<World> command) => _commands.Add(command);

    public void Apply(World world)
    {
        for (int i = 0; i < _commands.Count; i++)
            _commands[i](world);

        _commands.Clear();
    }
}