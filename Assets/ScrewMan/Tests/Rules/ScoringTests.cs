using System.Linq;
using NUnit.Framework;
using ScrewMan;

/// <summary>Only leaves score: 100 each, as in 2015.</summary>
public class ScoringTests
{
    [Test]
    public void ALeafOnHisWayIsTakenOnceForAHundredPoints()
    {
        var leaf = Thing.Leaf(300f, 55f);
        var trial = new Trial(leaf).Go(3f);

        Assert.That(trial.Run.Leaves, Is.EqualTo(1));
        Assert.That(trial.Log.Where(h => h.What == What.LeafTaken).Select(h => (h.Points, h.X, h.Y)), Is.EqualTo(new[] { (100, 300f, 55f) }));
        Assert.That(leaf.Taken, Is.True);
    }

    [Test]
    public void RunningAHundredMetresWithNoLeafScoresNothing()
    {
        var trial = new Trial().GoUntil(run => run.Metres >= 100);

        // 50 of the track are one metre.
        Assert.That(trial.Runner.Distance, Is.EqualTo(5000f).Within(3f));
        Assert.That(trial.Log.Sum(h => h.Points), Is.EqualTo(0));
    }

    [Test]
    public void AHighLeafNeedsADoubleJump()
    {
        var walked = new Trial(Thing.Leaf(600f, 330f)).Go(4f);
        var jumped = new Trial(Thing.Leaf(600f, 330f)).GoUntilNear(600f, 0.6f * Runner.Speed).Press().Go(0.5f);
        var twice = new Trial(Thing.Leaf(600f, 330f)).GoUntilNear(600f, 0.55f * Runner.Speed).Press().Go(0.1f - Trial.Tick).Press().Go(1f);

        Assert.That((walked.Run.Leaves, jumped.Run.Leaves, twice.Run.Leaves), Is.EqualTo((0, 0, 1)));
    }

    [Test]
    public void ALowLeafIsTakenWhileHeIsLow()
    {
        var trial = new Trial(Thing.Leaf(600f, 57f)).GoUntilNear(600f, 100f).Go(0.8f, Trial.Slide);

        Assert.That(trial.Run.Leaves, Is.EqualTo(1));
    }

    [Test]
    public void ALeafIsNoObstacle()
    {
        var trial = new Trial(Thing.Leaf(300f, 55f), Thing.Leaf(340f, 55f)).Go(3f);

        Assert.That((trial.Run.Hearts, trial.Run.Leaves), Is.EqualTo((3, 2)));
    }

    [Test]
    public void AHeartLostDoesNotStopHimFromTakingLeaves()
    {
        var trial = new Trial(Thing.Snail(600f), Thing.Leaf(620f, 55f), Thing.Leaf(700f, 55f)).Go(4f);

        Assert.That((trial.Run.Hearts, trial.Run.Leaves), Is.EqualTo((2, 2)));
    }
}
