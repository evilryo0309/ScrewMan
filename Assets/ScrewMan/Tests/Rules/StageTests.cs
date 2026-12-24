using System;
using System.Linq;
using Kit;
using NUnit.Framework;
using ScrewMan;

/// <summary>What a look reads to draw one frame.</summary>
public class StageTests
{
    private const float Frame = 1f / 60f;

    private static Stage Open(bool calm = false) =>
        new Stage(new Session(seed: 5, best: 0), Words.En, calm) { Field = Field.Fit(1920, 1080) };

    private static Stage Start(bool calm = false)
    {
        var stage = Open(calm);
        stage.Advance(Frame, default, press: true);
        return stage;
    }

    private static void Play(Stage stage, float seconds, Func<Run, Controls> pilot)
    {
        for (var left = seconds; left > Frame / 2f; left -= Frame) stage.Advance(Frame, pilot(stage.Session.Run), press: false);
    }

    private static void PlayUntil(Stage stage, What what)
    {
        for (var frame = 0; frame < 3600; frame++)
        {
            stage.Advance(Frame, default, press: false);
            if (stage.Session.Happenings.Any(h => h.What == what)) return;
        }
        Assert.Fail($"{what} never happened");
    }

    [Test]
    public void TheDigitsShowTheYearOnTheTitleAndRollToTheScore()
    {
        var stage = Open();
        Assert.That(stage.Digits.Now, Is.EqualTo(2015));

        stage.Advance(Frame, default, press: true);

        Assert.That((stage.Digits.Before, stage.Digits.Now), Is.EqualTo((2015, 0)));
        Assert.That(stage.Digits.Share, Is.LessThan(1f));
    }

    [TestCase(true, "Tap the left side to jump, and again in the air.", "Hold the right side to slide under planks.")]
    [TestCase(false, "Space or left click to jump, and again in the air.", "Hold ↓ or right click to slide under planks.")]
    public void ThePlayerReadsHowToPlayWithWhatIsAtHand(bool touch, string jump, string slide)
    {
        var stage = Open();
        stage.Touch = touch;

        Assert.That(stage.HowTo, Is.EqualTo((jump, slide)));
    }

    [Test]
    public void TheWordsSayWhenItWasMadeAndThatItIsRedrawn()
    {
        Assert.That(Words.En.Made, Is.EqualTo("A runner from 2015, remade in 2026"));
        Assert.That(Words.Zh.Made, Is.EqualTo("2015 年的跑酷遊戲，2026 年重做"));
        Assert.That(Words.En.Remade, Is.EqualTo("The rules of the original. All art redrawn."));
        Assert.That(Words.Zh.Remade, Is.EqualTo("規則照原作，畫面全部重畫"));
        Assert.That(Words.Zh.TryAgain, Is.EqualTo("再次挑戰吧"));
    }

    [Test]
    public void TheRushFollowsTheTempoAndRestsOnTheTitle()
    {
        var stage = Open();
        Play(stage, 12f, _ => default);
        Assert.That(stage.Rush, Is.EqualTo(0f));

        stage.Advance(Frame, default, press: true);
        for (var frame = 0; frame < 900 && stage.Session.Tempo.Scale < 2f; frame++) stage.Advance(Frame, CarefulPilot.Play(stage.Session.Run), press: false);

        Assert.That(stage.Rush, Is.EqualTo(1f));
    }

    [Test]
    public void AHitHoldsTheWorldStillForAMomentAndShakesItALittle()
    {
        var stage = Start();
        PlayUntil(stage, What.Hurt);
        var at = stage.Session.Run.Runner.Distance;
        Assert.That(stage.Shake, Is.EqualTo(0.4f).Within(0.001f));

        Play(stage, 2f * Frame, _ => default);
        // 0.03 of the 0.033 seconds are held back, so he moves a tenth of the 8 he would.
        Assert.That(stage.Session.Run.Runner.Distance - at, Is.EqualTo(0.8f).Within(1.3f));

        Play(stage, 0.3f, _ => default);
        Assert.That(stage.Session.Run.Runner.Distance - at, Is.EqualTo(0.303f * Runner.Speed).Within(4.1f));
        Assert.That(stage.Shake, Is.EqualTo(0f));
    }

    [Test]
    public void TheLastHeartShakesTheScreenHardForAMoment()
    {
        var stage = Start();
        PlayUntil(stage, What.Died);
        Assert.That(stage.Effects.Any(e => e.What.What == What.Died), Is.True);
        Assert.That(stage.Shake, Is.EqualTo(1f));

        Play(stage, 0.14f, _ => default);
        Assert.That(stage.Shake, Is.InRange(0.1f, 0.4f));

        Play(stage, 3f, _ => default);
        Assert.That(stage.Effects, Is.Empty);
        Assert.That(stage.Shake, Is.EqualTo(0f));
    }

    [Test]
    public void ReducedMotionNeitherShakesNorStops()
    {
        var stage = Start(calm: true);
        PlayUntil(stage, What.Hurt);
        var at = stage.Session.Run.Runner.Distance;
        Assert.That(stage.Shake, Is.EqualTo(0f));

        Play(stage, 2f * Frame, _ => default);
        Assert.That(stage.Session.Run.Runner.Distance - at, Is.EqualTo(8.06f).Within(0.1f));

        PlayUntil(stage, What.Died);
        Assert.That(stage.Shake, Is.EqualTo(0f));
    }

    [Test]
    public void TheClockOfTheLookRunsOnWhileTheWorldIsHeld()
    {
        var stage = Start();
        PlayUntil(stage, What.Hurt);
        var clock = stage.Clock;

        Play(stage, 2f * Frame, _ => default);

        Assert.That(stage.Clock - clock, Is.EqualTo(2f * Frame).Within(1e-4f));
    }

    [Test]
    public void NothingMovesBehindThePauseScreen()
    {
        var stage = Start();
        PlayUntil(stage, What.Hurt);
        stage.Session.Halt();
        var before = (stage.Clock, stage.Shake, stage.Effects.Count, stage.Effects[0].Age, stage.Digits.Share);

        Play(stage, 5f, _ => default);

        Assert.That((stage.Clock, stage.Shake, stage.Effects.Count, stage.Effects[0].Age, stage.Digits.Share), Is.EqualTo(before));
    }

    [TestCase(PauseChoice.StartAgain)]
    [TestCase(PauseChoice.Title)]
    public void ANewStartKeepsNothingOfTheOldRunOnTheScreen(PauseChoice choice)
    {
        var stage = Start();
        PlayUntil(stage, What.Hurt);
        stage.Session.Halt();

        stage.Advance(Frame, default, press: false, choice);

        Assert.That(stage.Effects.Select(e => e.What.What), Has.None.EqualTo(What.Hurt));
        Assert.That(stage.Shake, Is.EqualTo(0f));
        Assert.That(stage.Digits.Now, Is.EqualTo(choice == PauseChoice.Title ? Stage.FirstYear : 0));
    }

    [Test]
    public void AfterAPauseTheEffectsGoOnWhereTheyWere()
    {
        var stage = Start();
        PlayUntil(stage, What.Hurt);
        stage.Session.Halt();

        stage.Advance(Frame, default, press: false, PauseChoice.GoOn);

        Assert.That(stage.Effects.Select(e => e.What.What), Does.Contain(What.Hurt));
    }

    [Test]
    public void ThePauseScreenSpeaksOfARunAndNotOfALevel()
    {
        Assert.That((Words.Zh.Pause.Paused, Words.Zh.Pause.GoOn, Words.Zh.Pause.StartAgain, Words.Zh.Pause.Title), Is.EqualTo(("暫停", "繼續", "重新開始", "回到標題")));
        Assert.That((Words.En.Pause.Paused, Words.En.Pause.GoOn, Words.En.Pause.StartAgain, Words.En.Pause.Title), Is.EqualTo(("PAUSED", "Go on", "Start again", "Back to title")));
    }
}
