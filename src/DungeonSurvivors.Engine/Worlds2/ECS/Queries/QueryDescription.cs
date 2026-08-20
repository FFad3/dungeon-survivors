using DungeonSurvivors.Engine.Worlds2.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Queries;

internal readonly record struct QueryDescription(
    ComponentSignature All,
    ComponentSignature Any,
    ComponentSignature None)
{
    public QueryDescription With(ComponentId componentId)
        => this with
        {
            All = All.With(componentId)
        };

    public QueryDescription WithAny(ComponentId componentId)
        => this with
        {
            Any = Any.With(componentId)
        };

    public QueryDescription Without(ComponentId componentId)
        => this with
        {
            None = None.With(componentId)
        };

    public bool Matches(ComponentSignature signature)
        => signature.ContainsAll(All)
           && (Any.IsEmpty || signature.ContainsAny(Any))
           && signature.ContainsNone(None);

    public static QueryDescription Empty => new(
        ComponentSignature.Empty,
        ComponentSignature.Empty,
        ComponentSignature.Empty);
}