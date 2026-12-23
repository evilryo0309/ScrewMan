using NUnit.Framework;
using ScrewMan;

/// <summary>What costs a heart, and how each of the three obstacles is passed. Every obstacle here stands 600 ahead.</summary>
public class DangerTests
{
    private const float At = 600f;
    /// <summary>The lowest, the usual and the highest room the 2015 map leaves under a plank.</summary>
    private const float LowPlank = 95f, Plank = 105.3f, HighPlank = 116.1f;

    private static Thing Obstacle(Kind kind) => kind == Kind.Snail ? Thing.Snail(At) : kind == Kind.Plant ? Thing.Plant(At) : Thing.Plank(At, Plank);

    [TestCase(Kind.Snail)]
    [TestCase(Kind.Plant)]
    [TestCase(Kind.Plank)]
    public void RunningStraightOnCostsOneHeartAndNoMore(Kind kind)
    {
        var obstacle = Obstacle(kind);
        var trial = new Trial(obstacle).Go(4f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(2));
        Assert.That(trial.Count(What.Hurt), Is.EqualTo(1));
        Assert.That(trial.Run.Over, Is.False);
        Assert.That(trial.Log.Find(h => h.What == What.Hurt).X, Is.EqualTo(obstacle.Left - Runner.Width / 2f).Within(3f));
    }

    [TestCase(0.37f)]
    [TestCase(0.5f)]
    [TestCase(0.56f)]
    public void ASingleJumpClearsASnail(float secondsEarly)
    {
        var trial = new Trial(Thing.Snail(At)).GoUntilNear(At, secondsEarly * Runner.Speed).Press().Go(2f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(3));
    }

    [TestCase(0.2f)]
    [TestCase(0.75f)]
    public void AJumpTooLateOrTooEarlyDoesNotClearASnail(float secondsEarly)
    {
        var trial = new Trial(Thing.Snail(At)).GoUntilNear(At, secondsEarly * Runner.Speed).Press().Go(2f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(2));
    }

    [Test]
    public void NoSingleJumpClearsAPlant()
    {
        for (var early = 0f; early < 1.2f; early += 0.02f)
        {
            var trial = new Trial(Thing.Plant(At)).GoUntilNear(At, early * Runner.Speed).Press().Go(2f);

            Assert.That(trial.Run.Hearts, Is.EqualTo(2), $"a jump {early} s before it");
        }
    }

    [TestCase(0.35f)]
    [TestCase(0.43f)]
    [TestCase(0.5f)]
    public void ADoubleJumpClearsAPlant(float secondsEarly)
    {
        var trial = new Trial(Thing.Plant(At)).GoUntilNear(At, (secondsEarly + 0.1f) * Runner.Speed).Press().Go(0.1f - Trial.Tick).Press().Go(2f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(3));
    }

    [TestCase(LowPlank)]
    [TestCase(Plank)]
    [TestCase(HighPlank)]
    public void HoldingLowUnderAPlankCostsNothing(float room)
    {
        var plank = Thing.Plank(At, room);
        var trial = new Trial(plank).GoUntilNear(plank.Left, 60f).Go(1.2f, Trial.Slide).Go(1f);

        Assert.That(trial.Runner.Distance, Is.GreaterThan(plank.Right + 100f));
        Assert.That(trial.Run.Hearts, Is.EqualTo(3));
    }

    [Test]
    public void StandingUpUnderAPlankCostsAHeart()
    {
        var trial = new Trial(Thing.Plank(At, Plank)).GoUntilNear(At, 60f).Go(0.2f, Trial.Slide).Go(1f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(2));
    }

    [Test]
    public void NoJumpGetsPastAPlank()
    {
        for (var early = 0f; early < 1.6f; early += 0.02f)
        {
            var single = new Trial(Thing.Plank(At, HighPlank)).GoUntilNear(At, early * Runner.Speed).Press().Go(3f);
            var twice = new Trial(Thing.Plank(At, HighPlank)).GoUntilNear(At, early * Runner.Speed).Press().Go(0.1f).Press().Go(3f);

            Assert.That((single.Run.Hearts, twice.Run.Hearts), Is.EqualTo((2, 2)), $"a jump {early} s before it");
        }
    }

    [Test]
    public void ASnailIsRoundSoHisHeelPassesItsShoulder()
    {
        // He comes down behind the snail. At the height of its middle a box would still reach him, the circle does not.
        var snail = Thing.Snail(At);
        var hit = new Trial(snail).GoUntilNear(At, 0.67f * Runner.Speed).Press().Go(2f);
        var grazed = new Trial(snail).GoUntilNear(At, 0.6f * Runner.Speed).Press().Go(2f);

        Assert.That((hit.Run.Hearts, grazed.Run.Hearts), Is.EqualTo((2, 3)));
    }

    [Test]
    public void TwoHitsLeaveOneHeartAndTheThirdEndsTheRun()
    {
        var trial = new Trial(Thing.Snail(600f), Thing.Plant(1200f), Thing.Snail(1800f));

        trial.GoUntilNear(1500f);
        Assert.That((trial.Run.Hearts, trial.Run.Over), Is.EqualTo((1, false)));

        trial.Go(3f);
        Assert.That((trial.Run.Hearts, trial.Run.Over), Is.EqualTo((0, true)));
        Assert.That((trial.Count(What.Hurt), trial.Count(What.Died)), Is.EqualTo((2, 1)));
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Down));
    }

    [Test]
    public void NothingMovesAfterTheLastHeart()
    {
        var trial = new Trial(Thing.Snail(300f), Thing.Snail(600f), Thing.Snail(900f)).Go(5f);
        var stoppedAt = trial.Runner.Distance;

        trial.Go(2f, Trial.Jump);

        Assert.That(trial.Runner.Distance, Is.EqualTo(stoppedAt).And.InRange(840f, 900f));
        Assert.That(trial.Count(What.Jumped), Is.EqualTo(0));
        Assert.That(trial.Count(What.Died), Is.EqualTo(1));
    }

    [Test]
    public void AfterAHitNothingHurtsForSixTenthsOfASecond()
    {
        // 0.6 seconds are 145 of ground. The second snail is first touched 100 after the first, the third 300 after.
        var trial = new Trial(Thing.Snail(600f), Thing.Snail(700f), Thing.Snail(900f)).GoUntilNear(800f);
        Assert.That(trial.Run.Hearts, Is.EqualTo(2));

        trial.Go(1f);
        Assert.That(trial.Run.Hearts, Is.EqualTo(1));
    }

    [Test]
    public void WhatHeTouchedWhileSafeCannotHurtHimWhenTheSafeTimeEnds()
    {
        // Two planks side by side, as in the second chunk. He is under them for 1.3 seconds.
        var trial = new Trial(Thing.Plank(600f, Plank), Thing.Plank(600f + Thing.PlankWidth, Plank)).Go(5f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(2));
    }

    [Test]
    public void ASnailAPlantAndASnailPackedTogetherCostOneHeartNotThree()
    {
        // The cluster of the fourth chunk. In 2015 a stumble into it took all three hearts.
        var trial = new Trial(Thing.Snail(600f), Thing.Plant(627f), Thing.Snail(668.6f)).Go(5f);

        Assert.That(trial.Run.Hearts, Is.EqualTo(2));
    }

    [Test]
    public void TheSafeTimeIsCountedOnTheGamesClock()
    {
        var trial = new Trial(Thing.Snail(600f)) { Tempo = 2f };
        trial.GoUntil(run => run.Hearts < 3);
        Assert.That(trial.Run.Safe, Is.EqualTo(0.6f).Within(0.02f));

        trial.Go(0.2f);
        Assert.That(trial.Run.Safe, Is.EqualTo(0.2f).Within(0.02f));

        trial.Go(0.2f);
        Assert.That(trial.Run.Safe, Is.EqualTo(0f));
    }
}
