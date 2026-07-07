using DungeonSurvivors.Engine.ECS.Entities;

namespace DungeonSurvivors.Engine.ECS.Components;

internal class QueryManager(ComponentManager componentManager)
{
    public IEnumerable<Entity> With<T1>()
        where T1 : struct
    {
        if (!componentManager.TryStorage<T1>(out var storage))
            yield break;

        for (int i = 0; i < storage.Count; i++)
            yield return storage.EntityAt(i);
    }

    public IEnumerable<Entity> With<T1, T2>()
        where T1 : struct
        where T2 : struct
    {
        if (!TryGetStorages<T1, T2>(out var storages))
            yield break;

        var primary = storages[0];

        for (int i = 0; i < primary.Count; i++)
        {
            var entity = primary.EntityAt(i);
            if (HasAllExceptPrimary(entity, storages))
                yield return entity;
        }
    }

    public IEnumerable<Entity> With<T1, T2, T3>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        if (!TryGetStorages<T1, T2, T3>(out var storages))
            yield break;

        var primary = storages[0];

        for (int i = 0; i < primary.Count; i++)
        {
            var entity = primary.EntityAt(i);
            if (HasAllExceptPrimary(entity, storages))
                yield return entity;
        }
    }


    public IEnumerable<Entity> With<T1, T2, T3, T4>()
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
    {
        if (!TryGetStorages<T1, T2, T3, T4>(out var storages))
            yield break;

        var primary = storages[0];

        for (int i = 0; i < primary.Count; i++)
        {
            var entity = primary.EntityAt(i);
            if (HasAllExceptPrimary(entity, storages))
                yield return entity;
        }
    }

    private bool TryGetStorages<T1, T2>(
        out IReadOnlyList<IComponentStorage> storages)
        where T1 : struct
        where T2 : struct
    {
        var result = new List<IComponentStorage>(capacity: 3);

        if (!componentManager.TryStorage<T1>(out var s1))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T2>(out var s2))
        {
            storages = [];
            return false;
        }


        result.Add(s1);
        result.Add(s2);

        result.Sort((a, b) => a.Count.CompareTo(b.Count));
        storages = result;
        return true;
    }

    private bool TryGetStorages<T1, T2, T3>(
        out IReadOnlyList<IComponentStorage> storages)
        where T1 : struct
        where T2 : struct
        where T3 : struct
    {
        var result = new List<IComponentStorage>(capacity: 3);

        if (!componentManager.TryStorage<T1>(out var s1))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T2>(out var s2))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T3>(out var s3))
        {
            storages = [];
            return false;
        }

        result.Add(s1);
        result.Add(s2);
        result.Add(s3);

        result.Sort((a, b) => a.Count.CompareTo(b.Count));
        storages = result;
        return true;
    }

    private bool TryGetStorages<T1, T2, T3, T4>(
        out IReadOnlyList<IComponentStorage> storages)
        where T1 : struct
        where T2 : struct
        where T3 : struct
        where T4 : struct
    {
        var result = new List<IComponentStorage>(capacity: 4);

        if (!componentManager.TryStorage<T1>(out var s1))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T2>(out var s2))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T3>(out var s3))
        {
            storages = [];
            return false;
        }

        if (!componentManager.TryStorage<T4>(out var s4))
        {
            storages = [];
            return false;
        }

        result.Add(s1);
        result.Add(s2);
        result.Add(s3);
        result.Add(s4);

        result.Sort((a, b) => a.Count.CompareTo(b.Count));
        storages = result;
        return true;
    }


    private bool HasAllExceptPrimary(Entity entity, IReadOnlyList<IComponentStorage> storages)
    {
        for (int i = 1; i < storages.Count; i++)
        {
            if (!storages[i].Has(entity))
                return false;
        }

        return true;
    }
}