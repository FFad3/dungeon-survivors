using DungeonSurvivors.Engine.Physics;
using DungeonSurvivors.Engine.Systems;

namespace DungeonSurvivors.Game;

/// <summary>
/// Reads contacts off the event stream and reports how many are flowing.
/// </summary>
/// <remarks>
/// It exists to prove the pipe end to end: physics emits, the loop commits, an
/// ordinary gameplay system reads — without knowing anything about the solver.
/// Real gameplay would react here instead of counting.
///
/// Events are double buffered, so what is read this frame was emitted during the
/// previous one. That one-frame lag is what makes the reader independent of where
/// it sits in the schedule.
/// </remarks>
public sealed class ContactReportSystem : ISystem
{
    private const int ReportEvery = 100;

    private int _frames;
    private long _total;
    private int _peak;

    public void Update(in SystemUpdateContext context)
    {
        var contacts = context.World.Events.Read<ContactEvent>();

        _total += contacts.Length;

        if (contacts.Length > _peak)
            _peak = contacts.Length;

        if (++_frames < ReportEvery)
            return;

        Console.WriteLine($"CONTACTS  avg {_total / (double)_frames,10:F1}  peak {_peak,8}  per frame");

        _frames = 0;
        _total = 0;
        _peak = 0;
    }
}
