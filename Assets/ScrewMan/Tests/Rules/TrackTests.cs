using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;
using ScrewMan;

/// <summary>The map is the six chunks of 2015, joined at random. It never ends, and a careful player gets through all of it.</summary>
public class TrackTests
{
    private const float Unit = 270f;

    private static Track Laid(uint seed) => new Track(new Dice(seed));

    private static List<Thing> MapOf(uint seed, float length)
    {
        var track = Laid(seed);
        var map = new List<Thing>(track.Things);
        for (var at = 0f; at < length; at += 200f)
        {
            track.Follow(at);
            map.AddRange(track.Things.Except(map).ToList());
        }
        return map;
    }

    private static string Describe(IEnumerable<Thing> map) => string.Join(" ", map.Select(t => $"{t.Kind}@{t.X:0}/{t.Y:0}"));

    private static string Obstacles(Chunk chunk) => string.Join(", ", chunk.Lay(0f).Where(t => t.Kind != Kind.Leaf).OrderBy(t => t.Left)
        .Select(t => FormattableString.Invariant($"{t.Kind.ToString().ToLowerInvariant()} {t.Left / Unit:0.00}")));

    // Lengths and left edges in the units of the old game, as they were measured in its build.
    [TestCase(0, 5.31f, 34, "snail 0.98, plant 2.59, plank 4.09")]
    [TestCase(1, 5.31f, 28, "snail 0.76, plank 1.91, plank 2.42, plant 3.80")]
    [TestCase(2, 5.23f, 33, "snail 0.73, snail 0.98, snail 1.74, plant 3.33, plank 4.09")]
    [TestCase(3, 5.23f, 34, "snail 0.63, plant 0.73, snail 0.88, snail 1.67, plant 1.77, snail 1.92, snail 2.83, plant 2.93, snail 3.08, plank 4.09")]
    [TestCase(4, 6.41f, 25, "snail 0.98, snail 2.06, snail 3.12, snail 4.14, snail 5.14")]
    [TestCase(5, 7.45f, 50, "snail 0.62, plank 1.59, plant 2.59, plank 3.43, plant 4.43, plank 5.27, plant 6.28")]
    public void EachChunkHoldsWhatItHeldIn2015(int number, float length, int leaves, string obstacles)
    {
        var chunk = Chunks.All[number];

        Assert.That(Chunks.All.Count, Is.EqualTo(6));
        Assert.That(chunk.Length, Is.EqualTo(length * Unit).Within(0.01f));
        Assert.That(chunk.Lay(0f).Count(t => t.Kind == Kind.Leaf), Is.EqualTo(leaves));
        Assert.That(Obstacles(chunk), Is.EqualTo(obstacles));
    }

    [Test]
    public void EverythingStandsOnTheGroundOrHangsOverIt()
    {
        foreach (var thing in Chunks.All.SelectMany(chunk => chunk.Lay(0f)))
        {
            // The snail and the plant of the second chunk stand 0.011 and 0.008 of a unit above the ground.
            if (thing.Kind == Kind.Snail || thing.Kind == Kind.Plant) Assert.That(thing.Bottom, Is.InRange(-0.1f, 3.1f));
            // The lowest plank leaves 0.352 of a unit, the highest 0.43.
            if (thing.Kind == Kind.Plank) Assert.That(thing.Bottom, Is.InRange(95f, 116.2f));
            if (thing.Kind == Kind.Leaf) Assert.That(thing.Bottom, Is.GreaterThan(0f));
        }
    }

    [Test]
    public void ALowRunnerFitsUnderEveryPlankAndAStandingOneUnderNone()
    {
        var lowest = Chunks.All.SelectMany(chunk => chunk.Lay(0f)).Where(t => t.Kind == Kind.Plank).Min(t => t.Bottom);

        Assert.That(lowest - Runner.LowHeight, Is.EqualTo(8f).Within(0.1f));
        Assert.That(Runner.Height, Is.GreaterThan(116.2f));
    }

    [Test]
    public void LayingAChunkTwiceGivesTwoSetsOfThings()
    {
        var first = Chunks.All[0].Lay(0f).ToList();
        var second = Chunks.All[0].Lay(1000f).ToList();

        Assert.That(second.Select(t => t.X - 1000f), Is.EqualTo(first.Select(t => t.X)).Within(0.01f));
        Assert.That(first.Intersect(second), Is.Empty);
    }

    [Test]
    public void EveryChunkComesUpAboutOneTimeInSix()
    {
        var dice = new Dice(2015);
        var times = new int[6];
        for (var i = 0; i < 6000; i++) times[Course.Pick(dice)]++;

        Assert.That(times, Is.All.InRange(840, 1200), string.Join(" ", times));
    }

    [Test]
    public void EveryRunOpensWithTheFirstChunkWhereItStoodIn2015([Range(1, 12)] int seed)
    {
        var trial = new Trial(Laid((uint)seed)).Go(6f);

        // The first leaf reached him after 3.4 seconds and the first snail after 4.5.
        Assert.That(trial.Log.FindIndex(h => h.What == What.LeafTaken), Is.GreaterThanOrEqualTo(0));
        Assert.That(trial.Log.Find(h => h.What == What.LeafTaken).X / Runner.Speed, Is.EqualTo(3.59f).Within(0.01f));
        Assert.That(trial.Log.Find(h => h.What == What.Hurt).X / Runner.Speed, Is.EqualTo(4.53f).Within(0.02f));
        Assert.That(trial.Run.Track.Things.Where(t => t.Kind != Kind.Leaf).Take(3).Select(t => t.Kind), Is.EqualTo(new[] { Kind.Snail, Kind.Plant, Kind.Plank }));
    }

    [Test]
    public void TheChunksAreJoinedEndToEndInTheOrderTheDiceGive([Values(1u, 7u, 99u)] uint seed)
    {
        var dice = new Dice(seed);
        var expected = new List<Thing>();
        var end = Course.FirstAt;
        for (var chunk = Chunks.All[0]; end < 30_000f; chunk = Chunks.All[Course.Pick(dice)])
        {
            expected.AddRange(chunk.Lay(end));
            end += chunk.Length;
        }

        var map = MapOf(seed, 28_000f).Where(t => t.X < 28_000f);

        Assert.That(Describe(map), Is.EqualTo(Describe(expected.Where(t => t.X < 28_000f))));
        Assert.That(Course.FirstAt, Is.EqualTo(850.5f).Within(0.01f));
    }

    [Test]
    public void TheSameSeedMakesTheSameMapAndAnotherSeedAnotherMap()
    {
        Assert.That(Describe(MapOf(7, 9000f)), Is.EqualTo(Describe(MapOf(7, 9000f))));
        Assert.That(Describe(MapOf(7, 9000f)), Is.Not.EqualTo(Describe(MapOf(8, 9000f))));
    }

    [Test]
    public void TheMapGoesOnAheadOfHimAndIsForgottenBehindHim()
    {
        var track = Laid(3);
        for (var at = 0f; at < 200_000f; at += 100f)
        {
            track.Follow(at);
            Assert.That(track.Things.Max(t => t.X), Is.GreaterThan(at + 900f), $"nothing ahead at {at}");
            Assert.That(track.Things.Min(t => t.X), Is.GreaterThan(at - 700f), $"old things kept at {at}");
        }
    }

    [Test]
    public void ACarefulPlayerPassesEachChunkWithAllHisHearts([Range(0, 5)] int number, [Values(1f, 2f)] float tempo)
    {
        var chunk = Chunks.All[number];
        var trial = new Trial(new Track(chunk.Lay(400f))) { Tempo = tempo };

        while (!trial.Run.Over && trial.Runner.Distance < 400f + chunk.Length + 300f) trial.Go(Trial.Tick, CarefulPilot.Play);

        Assert.That(trial.Run.Hearts, Is.EqualTo(3), $"first hurt at {trial.Log.Find(h => h.What == What.Hurt).X - 400f}");
        Assert.That(trial.Run.Leaves, Is.GreaterThan(chunk.Lay(0f).Count(t => t.Kind == Kind.Leaf) / 2));
    }

    [Test]
    public void ACarefulPlayerRunsForFiveMinutesOnAnyMapAtEitherSpeed([Range(1, 40)] int seed, [Values(1f, 2f)] float tempo)
    {
        var trial = new Trial(Laid((uint)seed)) { Tempo = tempo };

        trial.Go(300f / tempo, CarefulPilot.Play);

        Assert.That(trial.Run.Hearts, Is.EqualTo(3), $"first hurt at {trial.Log.Find(h => h.What == What.Hurt).X}");
        Assert.That(trial.Runner.Distance, Is.GreaterThan(72_000f));
    }

    [Test]
    public void DoingNothingEndsTheRunInTheFirstChunk([Range(1, 12)] int seed)
    {
        var trial = new Trial(Laid((uint)seed)).Go(60f);

        Assert.That(trial.Run.Over, Is.True);
        // The snail, the plant and the plank of the first chunk each take one heart.
        Assert.That(trial.Runner.Distance, Is.InRange(1900f, 1960f));
    }
}
