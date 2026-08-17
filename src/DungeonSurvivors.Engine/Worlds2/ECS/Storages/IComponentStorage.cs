namespace DungeonSurvivors.Engine.Worlds2.ECS.Storages;

/// <summary>
/// Represents a non-generic storage for component data.
/// Provides operations that do not require knowledge of the component type.
/// </summary>
internal interface IComponentStorage
{
    Type ComponentType { get; }
    int Count { get; }

    /// <summary>
    /// Removes the component stored at the specified index.
    /// Element order is not guaranteed to be preserved.
    /// </summary>
    void RemoveSwapBack(int index);

    /// <summary>
    /// Add default value of component
    /// </summary>
    void AddDefault();
    void Clear();
}

/// <summary>
/// Represents a strongly typed storage for components of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The component type stored in this storage.</typeparam>
internal interface IComponentStorage<T> : IComponentStorage
    where T : struct
{
    /// <summary>
    /// Adds a component to the storage.
    /// </summary>
    /// <param name="component">The component to add.</param>
    void Add(T component);

    /// <summary>
    /// Gets a reference to the component stored at the specified index.
    /// </summary>
    /// <param name="index">The index of the component.</param>
    /// <returns>A reference to the stored component.</returns>
    ref T Get(int index);
}