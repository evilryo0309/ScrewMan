using NUnit.Framework;
using ScrewMan;

/// <summary>He runs on his own. The player jumps, jumps again in the air, and holds him low.</summary>
public class MovingTests
{
    [Test]
    public void HeRunsAtOneSpeedAllTheTime()
    {
        var trial = new Trial().Go(1f);
        Assert.That(trial.Runner.Distance, Is.EqualTo(241.9f).Within(0.5f));

        trial.Go(59f);

        // 0.896 of the old game's units a second, and one unit is 270 here.
        Assert.That(trial.Runner.Distance, Is.EqualTo(14515f).Within(15f));
        Assert.That(trial.Runner.Y, Is.EqualTo(0f));
    }

    // The heights of the 2015 jump, with its blend back to the run over the last quarter.
    [TestCase(0.05f, 31.6f)]
    [TestCase(0.2f, 86.4f)]
    [TestCase(0.3f, 98.8f)]
    [TestCase(0.4f, 101f)]
    [TestCase(0.6f, 100.7f)]
    [TestCase(0.75f, 93.7f)]
    [TestCase(0.8f, 68.3f)]
    [TestCase(0.9f, 22.1f)]
    public void AJumpIsAFlatToppedHop(float after, float height)
    {
        var trial = new Trial().Press().Go(after);

        Assert.That(trial.Runner.Y, Is.EqualTo(height).Within(0.6f));
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Jump));
    }

    [Test]
    public void AJumpIsOverAfterOneSecond()
    {
        var trial = new Trial().Press().Go(0.98f);
        Assert.That(trial.Runner.Y, Is.GreaterThan(0f));

        trial.Go(0.04f);

        Assert.That((trial.Runner.Y, trial.Runner.Pose), Is.EqualTo((0f, Pose.Run)));
        Assert.That((trial.Count(What.Jumped), trial.Count(What.Landed)), Is.EqualTo((1, 1)));
    }

    [Test]
    public void HoldingOnJumpsOnlyOnce()
    {
        var trial = new Trial().Go(3f, Trial.Jump);

        Assert.That(trial.Count(What.Jumped), Is.EqualTo(1));
        Assert.That(trial.Count(What.JumpedAgain), Is.EqualTo(0));
        Assert.That(trial.Runner.Y, Is.EqualTo(0f));
    }

    [TestCase(0.02f)]
    [TestCase(0.3f)]
    [TestCase(0.5f)]
    [TestCase(0.74f)]
    public void ASecondPressLiftsHimToTheTopOfTheHopAndThenTwiceAsHigh(float after)
    {
        var trial = new Trial().Press().Go(after).Press();
        Assert.That(trial.Runner.Y, Is.EqualTo(99.9f).Within(0.1f));
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.DoubleJump));

        trial.Go(0.46f);
        Assert.That(trial.Runner.Y, Is.EqualTo(231.3f).Within(0.6f));

        trial.Go(0.29f);
        Assert.That(trial.Runner.Y, Is.EqualTo(137.2f).Within(0.6f));

        trial.Go(0.27f);
        Assert.That((trial.Runner.Y, trial.Runner.Pose), Is.EqualTo((0f, Pose.Run)));
        Assert.That(trial.Count(What.JumpedAgain), Is.EqualTo(1));
    }

    [Test]
    public void TheDoubleJumpNeverGoesHigherThanItsPeak()
    {
        var trial = new Trial().Press().Go(0.2f).Press();
        var highest = 0f;
        trial.Go(1.1f, run =>
        {
            highest = System.Math.Max(highest, run.Runner.Y);
            return default;
        });

        // 0.857 of the old units.
        Assert.That(highest, Is.EqualTo(231.4f).Within(0.3f));
    }

    [Test]
    public void AThirdPressDoesNothingInTheAir()
    {
        var trial = new Trial().Press().Go(0.2f).Press().Go(0.2f).Press().Go(0.26f - Trial.Tick);

        Assert.That(trial.Runner.Y, Is.EqualTo(231.3f).Within(0.6f));
        Assert.That(trial.Count(What.JumpedAgain), Is.EqualTo(1));

        trial.Go(1f);
        Assert.That(trial.Count(What.Jumped), Is.EqualTo(1));
    }

    [Test]
    public void ASecondPressInTheLastQuarterWaitsForTheGround()
    {
        var trial = new Trial().Press().Go(0.8f).Press().Go(0.1f - Trial.Tick);
        Assert.That(trial.Count(What.JumpedAgain), Is.EqualTo(0));
        Assert.That(trial.Runner.Y, Is.EqualTo(22.1f).Within(0.6f));

        trial.Go(0.2f);

        Assert.That(trial.Count(What.Jumped), Is.EqualTo(2));
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Jump));
    }

    [Test]
    public void AnEarlyPressIsKeptForAQuarterOfASecond()
    {
        var kept = new Trial().Press().Go(0.1f).Press().Go(0.78f).Press().Go(0.4f);
        var forgotten = new Trial().Press().Go(0.1f).Press().Go(0.7f).Press().Go(0.5f);

        Assert.That(kept.Count(What.Jumped), Is.EqualTo(2));
        Assert.That(forgotten.Count(What.Jumped), Is.EqualTo(1));
        Assert.That(forgotten.Runner.Pose, Is.EqualTo(Pose.Run));
    }

    [Test]
    public void HoldingLowKeepsHimLowAndLettingGoStandsHimUp()
    {
        var trial = new Trial();
        Assert.That(trial.Runner.Top, Is.EqualTo(156.3f).Within(0.1f));

        trial.Go(0.5f, Trial.Slide);
        Assert.That((trial.Runner.Pose, trial.Runner.Top, trial.Runner.Y), Is.EqualTo((Pose.Low, 87f, 0f)));
        Assert.That(trial.Count(What.Slid), Is.EqualTo(1));

        trial.Go(0.05f);
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Run));
        Assert.That(trial.Runner.Top, Is.EqualTo(156.3f).Within(0.1f));
    }

    [Test]
    public void HeCannotGoLowInTheAirAndGoesLowOnLandingWhenItIsStillHeld()
    {
        var trial = new Trial().Press().Go(0.9f, Trial.Slide);
        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Jump));
        Assert.That(trial.Count(What.Slid), Is.EqualTo(0));

        trial.Go(0.15f, Trial.Slide);

        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Low));
    }

    [Test]
    public void HeCannotJumpWhileLowButAPressJustBeforeHeStandsUpCounts()
    {
        var both = new Controls(jump: true, slide: true);
        var soon = new Trial().Go(0.3f, Trial.Slide).Go(Trial.Tick, both).Go(0.2f, Trial.Slide);
        var late = new Trial().Go(0.3f, Trial.Slide).Go(Trial.Tick, both).Go(0.3f, Trial.Slide);
        Assert.That(soon.Count(What.Jumped), Is.EqualTo(0));

        soon.Go(0.1f);
        late.Go(0.1f);

        Assert.That(soon.Count(What.Jumped), Is.EqualTo(1));
        Assert.That(late.Count(What.Jumped), Is.EqualTo(0));
    }

    [Test]
    public void AtDoubleTempoAJumpTakesHalfAsLongAndCoversTheSameGround()
    {
        var trial = new Trial { Tempo = 2f };
        trial.Press().Go(0.2f);
        Assert.That(trial.Runner.Y, Is.EqualTo(101f).Within(0.6f));

        trial.Go(0.31f);

        Assert.That(trial.Runner.Pose, Is.EqualTo(Pose.Run));
        Assert.That(trial.Runner.Distance, Is.EqualTo(241.9f + 4f).Within(6f));
    }
}
