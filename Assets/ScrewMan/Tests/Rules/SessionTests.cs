using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;
using ScrewMan;

/// <summary>A visit: the title, one run after another, the tempo and the score.</summary>
public class SessionTests
{
    private const float Frame = 1f / 60f;

    private static Session Open(int best = 0) => new Session(seed: 5, best);

    private static Session Start(int best = 0)
    {
        var session = Open(best);
        session.Advance(Frame, default, press: true);
        return session;
    }

    private static List<Happening> Play(Session session, float seconds, Func<Run, Controls> pilot)
    {
        var log = new List<Happening>();
        for (var left = seconds; left > Frame / 2f; left -= Frame)
        {
            session.Advance(Frame, pilot(session.Run), press: false);
            log.AddRange(session.Happenings);
        }
        return log;
    }

    private static List<Happening> PlayUntil(Session session, Func<bool> done, Func<Run, Controls> pilot)
    {
        var log = new List<Happening>();
        for (var frame = 0; frame < 7200 && !done(); frame++)
        {
            session.Advance(Frame, pilot(session.Run), press: false);
            log.AddRange(session.Happenings);
        }
        Assert.That(done(), Is.True);
        return log;
    }

    private static List<Happening> PlayToTheEnd(Session session) => PlayUntil(session, () => session.Flow.Step != FlowStep.Playing, _ => default);

    [Test]
    public void OnTheTitleHeRunsAloneOnAnEmptyMapAtNormalSpeed()
    {
        var session = Open();
        var log = Play(session, 30f, _ => new Controls(jump: true));

        Assert.That(log, Is.Empty);
        Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Title));
        Assert.That(session.Run.Over, Is.False);
        Assert.That(session.Run.Track.Things, Is.Empty);
        Assert.That(session.Run.Runner.Y, Is.EqualTo(0f));
        Assert.That(session.Score.Now, Is.EqualTo(0));
        Assert.That(session.Run.Runner.Distance, Is.EqualTo(30f * Runner.Speed).Within(5f));
    }

    [Test]
    public void APressStartsARunFromTheStartOfAMapWithThreeHearts()
    {
        var session = Open();
        Play(session, 5f, _ => default);

        session.Advance(Frame, default, press: true);

        Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Playing));
        Assert.That(session.Happenings.Select(h => h.What), Does.Contain(What.RunBegan));
        Assert.That(session.Run.Runner.Distance, Is.LessThan(10f));
        Assert.That(session.Run.Hearts, Is.EqualTo(3));
        Assert.That(session.Run.Track.Things, Is.Not.Empty);
    }

    [TestCase(0f)]
    [TestCase(2f)]
    public void ThePressThatStartsTheRunIsNotAJump(float waited)
    {
        var session = Open();
        Play(session, waited, _ => default);
        session.Advance(Frame, new Controls(jump: true), press: true);
        var log = Play(session, 0.3f, _ => new Controls(jump: true));
        Assert.That(log.Select(h => h.What), Has.None.EqualTo(What.Jumped));

        Play(session, 0.1f, _ => default);
        log = Play(session, 0.1f, _ => new Controls(jump: true));
        Assert.That(log.Select(h => h.What), Has.Exactly(1).EqualTo(What.Jumped));
    }

    [Test]
    public void ATapShorterThanOneStepOfTheRunStillJumps()
    {
        var session = Start();
        Play(session, 0.5f, _ => default);
        var log = new List<Happening>();
        // Two frames of a fast screen. Together they are shorter than one step of 1/120 s.
        session.Advance(0.003f, new Controls(jump: true), press: false);
        log.AddRange(session.Happenings);
        session.Advance(0.003f, default, press: false);
        log.AddRange(session.Happenings);

        log.AddRange(Play(session, 0.2f, _ => default));

        Assert.That(log.Select(h => h.What), Has.Exactly(1).EqualTo(What.Jumped));
        Assert.That(log.Select(h => h.What), Has.None.EqualTo(What.JumpedAgain));
    }

    [Test]
    public void TwoTapsInsideOneFrameAreTwoJumps()
    {
        var session = Start();
        Play(session, 0.5f, _ => default);
        var log = new List<Happening>();
        session.Advance(Frame, new Controls(jump: true), press: false);
        log.AddRange(session.Happenings);

        // A slow screen shows the finger down in one frame and down again in the next. It lifted in between.
        session.Advance(0f, default, press: false);
        session.Advance(Frame, new Controls(jump: true), press: false);
        log.AddRange(session.Happenings);

        Assert.That(log.Select(h => h.What), Is.EqualTo(new[] { What.Jumped, What.JumpedAgain }));
    }

    [Test]
    public void TheScoreIsAHundredForEachLeafAndNothingElse()
    {
        var session = Start();
        Play(session, 30f, CarefulPilot.Play);

        Assert.That(session.Run.Leaves, Is.GreaterThan(60));
        Assert.That(session.Run.Metres, Is.GreaterThan(100));
        Assert.That(session.Score.Now, Is.EqualTo(session.Run.Leaves * 100));
    }

    [Test]
    public void TheBestScoreStandsUntilItIsBeatenAndThenFollowsTheScore()
    {
        var session = Start(best: 500);
        PlayUntil(session, () => session.Run.Leaves == 3, CarefulPilot.Play);
        Assert.That((session.Score.Now, session.Score.Best, session.Score.IsRecord), Is.EqualTo((300, 500, false)));

        PlayUntil(session, () => session.Run.Leaves == 7, CarefulPilot.Play);
        Assert.That((session.Score.Now, session.Score.Best, session.Score.IsRecord), Is.EqualTo((700, 700, true)));
    }

    [Test]
    public void TheThirdHitEndsTheRunAndThatIsToldOnce()
    {
        var session = Start();
        var log = PlayToTheEnd(session);

        Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Lost));
        Assert.That(log.Select(h => h.What).Where(w => w == What.Hurt || w == What.Died || w == What.RunOver), Is.EqualTo(new[] { What.Hurt, What.Hurt, What.Died, What.RunOver }));
        Assert.That(Play(session, 3f, _ => default), Is.Empty);
    }

    [Test]
    public void TheNextRunStartsFromZeroWithThreeHeartsAndKeepsTheBest()
    {
        var session = Start();
        PlayToTheEnd(session);
        var best = session.Score.Best;
        Play(session, 1f, _ => default);

        session.Advance(Frame, default, press: true);

        Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Playing));
        Assert.That((session.Score.Now, session.Run.Hearts, session.Run.Leaves), Is.EqualTo((0, 3, 0)));
        Assert.That(session.Score.Best, Is.EqualTo(best).And.GreaterThan(0));
        Assert.That(session.Run.Runner.Distance, Is.LessThan(10f));
    }

    [Test]
    public void TheNextRunGetsAnotherOrderOfChunks()
    {
        string ObstaclesOfOneRun(Session session)
        {
            var seen = new List<Thing>();
            PlayUntil(session, () =>
            {
                seen.AddRange(session.Run.Track.Things.Where(t => t.Kind != Kind.Leaf).Except(seen).ToList());
                return session.Run.Runner.Distance > 12_000f;
            }, CarefulPilot.Play);
            return string.Join(" ", seen.Where(t => t.X < 12_000f).Select(t => $"{t.Kind}@{t.X:0}"));
        }

        var session = Start();
        var first = ObstaclesOfOneRun(session);
        PlayToTheEnd(session);
        Play(session, 1f, _ => default);
        session.Advance(Frame, default, press: true);

        Assert.That(ObstaclesOfOneRun(session), Is.Not.EqualTo(first));
    }

    [Test]
    public void WhileTheTempoIsUpTheWholeRunGoesTwiceAsFast()
    {
        var session = Start();
        Play(session, 3f, CarefulPilot.Play);
        var slowFrom = session.Run.Runner.Distance;
        Play(session, 1f, CarefulPilot.Play);
        Assert.That(session.Run.Runner.Distance - slowFrom, Is.EqualTo(241.9f).Within(2.5f));

        var log = PlayUntil(session, () => session.Tempo.Scale == 2f, CarefulPilot.Play);
        var fastFrom = session.Run.Runner.Distance;
        Play(session, 1f, CarefulPilot.Play);

        Assert.That(log.Select(h => h.What), Has.Member(What.FasterSoon).And.Member(What.Faster));
        Assert.That(session.Run.Runner.Distance - fastFrom, Is.EqualTo(483.8f).Within(5f));
        Assert.That(session.Run.Hearts, Is.EqualTo(3));
    }

    [Test]
    public void TheFirstSwingIsTimedFromTheStartOfEachRun()
    {
        var session = Start();
        PlayUntil(session, () => session.Tempo.Scale == 2f, CarefulPilot.Play);
        PlayToTheEnd(session);
        Play(session, 1f, _ => default);
        session.Advance(Frame, default, press: true);

        var log = new List<Happening>();
        for (var frame = 0; frame < 300; frame++)
        {
            session.Advance(Frame, CarefulPilot.Play(session.Run), press: false);
            log.AddRange(session.Happenings);
            Assert.That(session.Tempo.Scale, Is.EqualTo(1f), $"after {frame} frames");
        }

        Assert.That(log.Select(h => h.What), Has.None.EqualTo(What.Faster));
    }

    [Test]
    public void TheTempoStopsWithTheRun()
    {
        var session = Start();
        PlayToTheEnd(session);
        var scale = session.Tempo.Scale;

        var log = Play(session, 30f, _ => default);

        Assert.That(log, Is.Empty);
        Assert.That(session.Tempo.Scale, Is.EqualTo(scale));
    }

    [Test]
    public void TheGameRunsTheSameAtAnyFrameRate()
    {
        (float Seconds, int Leaves) ARunWithNoHandOnIt(int framesPerSecond)
        {
            var session = Start();
            var frames = 0;
            for (; session.Flow.Step == FlowStep.Playing && frames < 20 * framesPerSecond; frames++) session.Advance(1f / framesPerSecond, default, press: false);
            Assert.That(session.Flow.Step, Is.EqualTo(FlowStep.Lost));
            return ((float)frames / framesPerSecond, session.Run.Leaves);
        }

        var (slow, fast) = (ARunWithNoHandOnIt(30), ARunWithNoHandOnIt(144));

        Assert.That(slow.Seconds, Is.EqualTo(fast.Seconds).Within(0.04f));
        Assert.That(slow.Leaves, Is.EqualTo(fast.Leaves));
        // At normal speed he reaches the plank of the first chunk after 8 seconds. The tempo went up on the way.
        Assert.That(fast.Seconds, Is.InRange(5f, 7.5f));
    }

    [Test]
    public void ALongFrameDoesNotRunHimIntoAnythingUnseen()
    {
        var session = Start();

        session.Advance(30f, default, press: false);

        Assert.That(session.Run.Runner.Distance, Is.LessThan(40f));
    }

    [Test]
    public void APauseHoldsTheRunUntilThePlayerGoesOn()
    {
        var session = Start();
        Play(session, 1f, _ => default);
        var (at, tempo) = (session.Run.Runner.Distance, session.Tempo);
        session.Halt();

        var log = Play(session, 20f, _ => new Controls(jump: true));

        Assert.That(log, Is.Empty);
        Assert.That(session.Pause.Step, Is.EqualTo(PauseStep.Menu));
        Assert.That((session.Run.Runner.Distance, session.Tempo.Scale), Is.EqualTo((at, 1f)));

        session.Advance(Frame, default, press: false, PauseChoice.GoOn);
        Play(session, 1f, _ => default);
        Assert.That(session.Pause.IsOn, Is.False);
        Assert.That(session.Run.Runner.Distance - at, Is.EqualTo(Runner.Speed).Within(9f));
        Assert.That(session.Tempo, Is.SameAs(tempo));
    }

    [Test]
    public void ThePressThatGoesOnIsNotAJumpAndTheNextOneIs()
    {
        var session = Start();
        Play(session, 0.5f, _ => default);
        session.Halt();
        session.Advance(Frame, default, press: false, PauseChoice.GoOn);

        var log = Play(session, 0.3f, _ => new Controls(jump: true));
        Assert.That(log.Select(h => h.What), Has.None.EqualTo(What.Jumped));

        Play(session, 0.05f, _ => default);
        log = Play(session, 0.1f, _ => new Controls(jump: true));
        Assert.That(log.Select(h => h.What), Has.Exactly(1).EqualTo(What.Jumped));
    }

    [Test]
    public void AThumbThatStaysOnTheSlideSideKeepsHimLowAfterAPause()
    {
        var session = Start();
        Play(session, 0.5f, _ => default);
        Play(session, 0.2f, _ => new Controls(slide: true));
        session.Halt();
        session.Advance(Frame, default, press: false, PauseChoice.GoOn);

        Play(session, 0.2f, _ => new Controls(slide: true));

        Assert.That(session.Run.Runner.Pose, Is.EqualTo(Pose.Low));
    }

    [Test]
    public void ThePauseScreenStartsTheRunAgainAndKeepsTheBest()
    {
        var session = Start(best: 100);
        PlayUntil(session, () => session.Run.Leaves == 3, CarefulPilot.Play);
        session.Halt();

        session.Advance(Frame, default, press: false, PauseChoice.StartAgain);

        Assert.That(session.Happenings.Select(h => h.What), Does.Contain(What.RunBegan));
        Assert.That((session.Flow.Step, session.Pause.IsOn), Is.EqualTo((FlowStep.Playing, false)));
        Assert.That((session.Score.Now, session.Score.Best, session.Run.Hearts, session.Run.Leaves), Is.EqualTo((0, 300, 3, 0)));
        Assert.That(session.Run.Runner.Distance, Is.LessThan(10f));
        Assert.That(session.Run.Track.Things, Is.Not.Empty);
    }

    [Test]
    public void ThePauseScreenLeadsBackToTheTitle()
    {
        var session = Start();
        PlayUntil(session, () => session.Run.Leaves == 3, CarefulPilot.Play);
        session.Halt();

        session.Advance(Frame, default, press: false, PauseChoice.Title);

        Assert.That((session.Flow.Step, session.Pause.IsOn), Is.EqualTo((FlowStep.Title, false)));
        Assert.That(session.Run.Track.Things, Is.Empty);
        Assert.That(Play(session, 30f, _ => default), Is.Empty);
        Assert.That(session.Tempo.Scale, Is.EqualTo(1f));
        Assert.That(session.Score.Best, Is.EqualTo(300));
    }

    [Test]
    public void ThereIsNothingToPauseOnTheTitleAndAfterARun()
    {
        var session = Open();
        session.Halt();
        Assert.That((session.CanPause, session.Pause.IsOn), Is.EqualTo((false, false)));

        session.Advance(Frame, default, press: true);
        Assert.That(session.CanPause, Is.True);

        PlayToTheEnd(session);
        session.Halt();
        Assert.That((session.CanPause, session.Pause.IsOn), Is.EqualTo((false, false)));
    }

    [Test]
    public void APauseTellsNothingTwice()
    {
        var session = Start();
        PlayUntil(session, () => session.Happenings.Count > 0, CarefulPilot.Play);
        session.Halt();

        session.Advance(Frame, default, press: false);

        Assert.That(session.Happenings, Is.Empty);
    }
}
