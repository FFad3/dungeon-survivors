using DungeonSurvivors.Engine.Utils;

namespace DungeonSurvivors.Engine.Worlds2.ECS.Components;

// Type -> MetaData
// Id -> MetaData
// Register Type + MetaData
internal interface IComponentTypeRegistry
{
    int Count { get; }
    void Register(Type type, ComponentTypeKey key, ComponentUsage usage);
    ComponentTypeInfo Get<T>() where T : struct;
    ComponentTypeInfo Get(ComponentId id);
    bool TryGet(ComponentTypeKey key, out ComponentTypeInfo info);
}

internal sealed class ComponentTypeRegistry : IComponentTypeRegistry
{
    private readonly DualKeyDictionary<ComponentTypeKey, Type, ComponentTypeInfo> _infosMap =
        new(x => x.Key, x => x.Type);

    private readonly List<ComponentTypeInfo> _infos = new();
    public int Count => _infos.Count;

    public void Register(Type type, ComponentTypeKey key, ComponentUsage usage)
    {
        if (!type.IsValueType || type.IsEnum)
            throw new ArgumentException($"Component type '{type}' must be a non-enum value type.", nameof(type));

        var id = new ComponentId(_infos.Count);

        var info = new ComponentTypeInfo(
            id,
            type,
            key,
            usage);

        _infosMap.Add(info);
        _infos.Add(info);
    }

    public ComponentTypeInfo Get<T>()
        where T : struct
    {
        var type = typeof(T);

        if (_infosMap.TryGetValue(type, out var info))
            return info;

        throw new KeyNotFoundException($"Component type '{type}' is not registered.");
    }

    public ComponentTypeInfo Get(ComponentId id)
    {
        if ((uint)id.Value >= (uint)_infos.Count)
            throw new KeyNotFoundException($"Component type id '{id.Value}' is not registered.");

        return _infos[id.Value];
    }

    public bool TryGet(ComponentTypeKey key, out ComponentTypeInfo info)
    {
        return _infosMap.TryGetValue(key, out info);
    }
}