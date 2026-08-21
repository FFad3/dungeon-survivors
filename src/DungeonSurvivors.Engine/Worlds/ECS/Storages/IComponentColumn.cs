using DungeonSurvivors.Engine.Worlds.ECS.Components;

namespace DungeonSurvivors.Engine.Worlds.ECS.Storages;

/// <summary>
/// Represents a non-generic column for component data.
/// Provides operations for managing components without requiring
/// knowledge of their concrete component type.
/// </summary>
internal interface IComponentColumn
{
    ComponentId ComponentId { get; }

    /// <summary>
    /// Gets the type of component stored in this storage.
    /// </summary>
    Type ComponentType { get; }

    /// <summary>
    /// Gets the number of components currently stored.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Removes the component at the specified index using swap-back removal.
    /// </summary>
    /// <param name="index">The zero-based index of the component to remove.</param>
    /// <remarks>
    /// The removed element is replaced with the last element in the column,
    /// after which the last element is removed.
    /// This operation does not preserve element order.
    /// </remarks>
    void RemoveSwapBack(int index);

    /// <summary>
    /// Adds a component initialized to its default value to the end of the column.
    /// </summary>
    void Add();

    /// <summary>
    /// Removes all components from the column.
    /// </summary>
    void Clear();

    void CopyTo(int sourceIndex, IComponentColumn destination, int destinationIndex);
}

/// <summary>
/// Represents a strongly typed column for components of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The component type stored in this column.</typeparam>
internal interface IComponentColumn<T> : IComponentColumn
    where T : struct
{
    /// <summary>
    /// Adds the specified component to the end of the column.
    /// </summary>
    /// <param name="component">The component to add.</param>
    void Add(T component);

    /// <summary>
    /// Gets a mutable reference to the component stored at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the component.</param>
    /// <returns>A mutable reference to the stored component.</returns>
    ref T Get(int index);
    
    Span<T> AsSpan();
}