using System.Diagnostics;

namespace DungeonSurvivors.Engine.Utils;

public static class Profiler
{
    private sealed class Entry
    {
        public long TotalTicks;
        public long Samples;
    }

    private static readonly Dictionary<string, Entry> _entries = new();

    public static Scope Measure(string name)
        => new(name);

    public static void Print()
    {
        Console.WriteLine($"{new string('=',5)}MEASUREMENTS{new string('=',5)}");
        foreach (var (name, entry) in _entries)
        {
            if (entry.Samples == 0)
                continue;

            var avgTicks = (double)entry.TotalTicks / entry.Samples;
            var avgMs = avgTicks * 1000.0 / Stopwatch.Frequency;

            Console.WriteLine(
                $"{name}: {avgMs:F4} ms avg ({entry.Samples} samples)");
        }
    }

    private static void Add(string name, long ticks)
    {
        if (!_entries.TryGetValue(name, out var entry))
        {
            entry = new Entry();
            _entries.Add(name, entry);
        }

        entry.TotalTicks += ticks;
        entry.Samples++;
    }

    public readonly struct Scope : IDisposable
    {
        private readonly string _name;
        private readonly long _start;

        internal Scope(string name)
        {
            _name = name;
            _start = Stopwatch.GetTimestamp();
        }

        public void Dispose()
        {
            var elapsed = Stopwatch.GetTimestamp() - _start;
            Add(_name, elapsed);
        }
    }
}