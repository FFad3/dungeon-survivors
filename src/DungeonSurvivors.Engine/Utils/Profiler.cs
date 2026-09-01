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
        Console.WriteLine();
        Console.WriteLine("===== PROFILER =====");
        Console.WriteLine($"{"Name",-25} {"Avg [ms]",12} {"Avg [ns]",14} {"Samples",10}");
        
        foreach (var (name, entry) in _entries)
        {
            if (entry.Samples == 0)
                continue;

            var avgTicks = (double)entry.TotalTicks / entry.Samples;
            var avgMs = avgTicks * 1000.0 / Stopwatch.Frequency;
            var avgNs = avgTicks * 1_000_000_000.0 / Stopwatch.Frequency;

           
            Console.WriteLine($"{name,-25} {avgMs,12:F4} {avgNs,14:F2} {entry.Samples,10}");
        }
        
        Console.WriteLine(new string('-', 65));
    }

    /// <summary>
    /// Drops the accumulated history so the next print covers only the window
    /// since this call. Without it a one-off spike — a spawn burst, a warm-up —
    /// keeps dragging the averages long after it is over.
    /// </summary>
    public static void Reset()
    {
        foreach (var entry in _entries.Values)
        {
            entry.TotalTicks = 0;
            entry.Samples = 0;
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