using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Engine.Games;

internal sealed class SystemRegistryBuilder : ISystemRegistryBuilder
{
    private readonly Dictionary<Type, SystemDescriptor> _systems = [];

    private bool _isBuilt;

    public void Add<TSystem>(
        UpdateStage stage,
        int order = 0)
        where TSystem : class, IGameSystem
    {
        ThrowIfBuilt();

        Type systemType = typeof(TSystem);

        ValidateSystemType(systemType);

        // var descriptor = new SystemDescriptor(
        //     systemType,
        //     stage,
        //     order);
        //
        // if (!_systems.TryAdd(systemType, descriptor))
        // {
        //     SystemDescriptor existing = _systems[systemType];
        //
        //     throw new InvalidOperationException(
        //         $"System '{systemType.FullName}' is already registered " +
        //         $"in stage '{existing.Stage}' with order {existing.Order}.");
        // }
    }

    internal ISystemRegistry Build()
    {
        ThrowIfBuilt();

        SystemDescriptor[] snapshot = _systems.Values
            .OrderBy(descriptor => descriptor.Stage)
            .ThenBy(descriptor => descriptor.Order)
            //.ThenBy(descriptor => descriptor.SystemType.FullName, StringComparer.Ordinal)
            .ToArray();

        _isBuilt = true;

        return new SystemRegistry(snapshot);
    }

    private static void ValidateSystemType(Type systemType)
    {
        if (systemType.IsInterface)
        {
            throw new InvalidOperationException(
                $"System type '{systemType.FullName}' cannot be an interface.");
        }

        if (systemType.IsAbstract)
        {
            throw new InvalidOperationException(
                $"System type '{systemType.FullName}' cannot be abstract.");
        }

        if (systemType.ContainsGenericParameters)
        {
            throw new InvalidOperationException(
                $"System type '{systemType.FullName}' cannot contain " +
                "unbound generic parameters.");
        }
    }

    private void ThrowIfBuilt()
    {
        if (_isBuilt)
        {
            throw new InvalidOperationException(
                "System registry builder has already been built.");
        }
    }
}

internal sealed record SystemDescriptor(
    IGameSystem System,
    UpdateStage Stage,
    int Order);