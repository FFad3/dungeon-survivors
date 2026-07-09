namespace DungeonSurvivors.Engine.Rendering;

/// <summary>
/// Points the renderer at one queued item: its item type, its index within that
/// type's storage, and the space it draws in. Ordering lives in a parallel
/// sort-key array inside the queue (see <see cref="RenderSortKey"/>); this ref
/// carries only what the backend needs to dispatch, fetch and place the item.
/// </summary>
public readonly struct RenderCommandRef(Type type, int index, RenderSpace space)
{
    public readonly Type Type = type;
    public readonly int Index = index;
    public readonly RenderSpace Space = space;
}
