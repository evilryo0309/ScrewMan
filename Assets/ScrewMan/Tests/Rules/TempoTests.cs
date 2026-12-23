using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;
using ScrewMan;

/// <summary>The swing between normal and double speed, as in 2015 but timed from the start of each run.</summary>
public class TempoTests
{
    private const float Tick = 1f / 120f;

    /// <summary>Runs the tempo and notes when each thing happened and how fast the clock ran at each tick.</summary>
    private static (List<(float At, What What)> Log, List<float> Scales) Run(uint seed, float seconds)
    {
        var tempo = new Tempo(new Dice(seed));
        var happened = new List<Happening>();
        var log = new List<(float, What)>();
        var scales = new List<float>();
        for (var tick = 1; tick * Tick <= seconds; tick++)
        {
            happened.Clear();
            tempo.Tick(Tick, happened);
            log.AddRange(happened.Select(h => (tick * Tick, h.What)));
            scales.Add(tempo.Scale);
        }
        return (log, scales);
    }

    private static float ScaleAt(List<float> scales, float at) => scales[(int)(at / Tick + 0.5f) - 1];

    [Test]
    public void TheFirstFiveSecondsAreAtNormalSpeedAndTheFirstSwingComesWithinTen([Range(1, 30)] int seed)
    {
        var (log, scales) = Run((uint)seed, 11f);
        var first = log.First(h => h.What == What.Faster).At;

        Assert.That(first, Is.InRange(5f, 10f));
        Assert.That(scales.Take((int)(first / Tick) - 1), Is.All.EqualTo(1f));
    }

    [Test]
    public void ASwingReachesDoubleSpeedInSevenTenthsOfASecondAndEasesInAndOut([Range(1, 10)] int seed)
    {
        var (log, scales) = Run((uint)seed, 12f);
        var start = log.First(h => h.What == What.Faster).At;

        Assert.That(ScaleAt(scales, start + 0.1f), Is.InRange(1.001f, 1.06f));
        Assert.That(ScaleAt(scales, start + 0.35f), Is.InRange(1.4f, 1.8f));
        Assert.That(ScaleAt(scales, start + 0.6f), Is.InRange(1.95f, 1.9999f));
        Assert.That(ScaleAt(scales, start + 0.71f), Is.EqualTo(2f));
    }

    [Test]
    public void TheSpeedOnlyClimbsOnTheWayUpAndOnlyDropsOnTheWayDown()
    {
        var (log, scales) = Run(4, 40f);
        float up = log.First(h => h.What == What.Faster).At, down = log.First(h => h.What == What.Slower).At;
        List<float> Span(float from) => scales.Skip((int)(from / Tick)).Take((int)(0.7f / Tick)).ToList();

        Assert.That(Span(up), Is.Ordered.Ascending);
        Assert.That(Span(down), Is.Ordered.Descending);
        Assert.That(ScaleAt(scales, down + 0.71f), Is.EqualTo(1f));
    }

    [Test]
    public void EachSpeedHoldsForFiveToTenSecondsAndTheyTakeTurns([Values(1u, 2u, 3u)] uint seed)
    {
        var (log, scales) = Run(seed, 1200f);
        var swings = log.Where(h => h.What != What.FasterSoon).ToList();
        var holds = swings.Zip(swings.Skip(1), (a, b) => b.At - a.At - Tempo.ChangeFor).ToList();

        Assert.That(swings.Count, Is.GreaterThan(110));
        Assert.That(swings.Select(h => h.What), Is.EqualTo(swings.Select((_, i) => i % 2 == 0 ? What.Faster : What.Slower)));
        Assert.That(holds, Is.All.InRange(4.99f, 10.01f));
        // The waits are drawn evenly from 5 to 10, so both ends show up over twenty minutes.
        Assert.That(holds.Min(), Is.LessThan(5.5f));
        Assert.That(holds.Max(), Is.GreaterThan(9.5f));
        Assert.That(scales.Where(s => s > 1f && s < 2f).Count(), Is.EqualTo(swings.Count * 83).Within(swings.Count * 2));
    }

    [Test]
    public void ItTellsThePlayerOneSecondBeforeTheSpeedDoublesAndSaysNothingBeforeItDrops()
    {
        var (log, _) = Run(9, 300f);
        var cues = log.Where(h => h.What == What.FasterSoon).Select(h => h.At).ToList();
        var ups = log.Where(h => h.What == What.Faster).Select(h => h.At).ToList();

        Assert.That(ups.Count, Is.GreaterThan(10));
        // The last cue may still wait for its swing when the five minutes are over.
        Assert.That(cues.Count - ups.Count, Is.InRange(0, 1));
        Assert.That(ups.Zip(cues, (up, cue) => up - cue), Is.All.EqualTo(1f).Within(0.02f));
    }
}
