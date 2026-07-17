using DungeonSurvivors.Engine.Games;

namespace DungeonSurvivors.Engine.Systems;

public interface IGameSystem
{
    void Update(in SystemUpdateContext context);
}

// internal sealed class SystemRunner
// {
//     private readonly IGameSystem[] _systems;
//
//     public SystemRunner(ISystemRegistry registry)
//     {
//         _systems = registry.Descriptors
//             .Select(CreateSystem)
//             .ToArray();
//     }
//
//     public void Update(in SystemUpdateContext context)
//     {
//         foreach (IGameSystem system in _systems)
//         {
//             system.Update(context);
//         }
//     }
//
//     private static IGameSystem CreateSystem(SystemDescriptor descriptor)
//     {
//         var instance = Activator.CreateInstance(descriptor);
//         return instance as IGameSystem
//                ?? throw new InvalidOperationException($"Could not create system {descriptor.SystemType.FullName}'.");
//     }
// }