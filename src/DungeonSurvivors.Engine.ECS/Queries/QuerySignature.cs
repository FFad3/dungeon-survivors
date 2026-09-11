using DungeonSurvivors.Engine.ECS.Components;

namespace DungeonSurvivors.Engine.ECS.Queries;

public readonly record struct QuerySignature(ComponentSignature All, ComponentSignature None)
{
    public QuerySignature Require(ComponentId componentId)
    {
        var all = All.With(componentId);

        if (all.Overlaps(None))
            throw new InvalidOperationException($"Component {componentId} is excluded by the query.");

        return new QuerySignature(all, None);
    }

    public bool Matches(ComponentSignature signature)
        => signature.ContainsAll(All) && !signature.Overlaps(None);
}