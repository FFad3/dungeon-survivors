namespace DungeonSurvivors.Engine.Rendering;

public interface IRenderPipelineBuilder
{
    IRenderPipelineBuilder Add(IRenderSystem system, int order = 0);
}

internal sealed class RenderPipelineBuilder
    : IRenderPipelineBuilder
{
    private readonly List<Registration> _systems = [];

    private int _sequence;
    private bool _isBuilt;

    public IRenderPipelineBuilder Add(
        IRenderSystem system,
        int order = 0)
    {
        ThrowIfBuilt();
        ArgumentNullException.ThrowIfNull(system);

        _systems.Add(
            new Registration(
                system,
                order,
                _sequence++));

        return this;
    }

    internal IRenderSystem[] Build()
    {
        ThrowIfBuilt();

        _isBuilt = true;

        return _systems
            .OrderBy(registration => registration.Order)
            .ThenBy(registration => registration.Sequence)
            .Select(registration => registration.System)
            .ToArray();
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException("Render pipeline builder has already been built.");
        }
    }

    private readonly record struct Registration(
        IRenderSystem System,
        int Order,
        int Sequence);
}