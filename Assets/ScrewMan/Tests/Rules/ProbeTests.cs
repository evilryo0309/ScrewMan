using System.Globalization;
using System.Threading;
using Kit;
using NUnit.Framework;
using ScrewMan;

public class ProbeTests
{
    private static readonly View View = View.Fit(390f, 844f, 390f, 844f);

    private static Stage Start(bool touch)
    {
        var stage = new Stage(new Session(seed: 5, best: 900), Words.En, calm: false) { Field = Field.Fit(390, 844), Touch = touch };
        stage.Advance(1f / 60f, default, press: true);
        return stage;
    }

    [Test]
    public void ItWritesTheGameAsJson()
    {
        var before = Thread.CurrentThread.CurrentCulture;
        try
        {
            // A culture with a decimal comma would break the JSON.
            Thread.CurrentThread.CurrentCulture = new CultureInfo("de-DE");

            var text = Probe.Describe(Start(touch: true), View);

            Assert.That(text, Does.StartWith("{\"step\":\"Playing\",\"howTo\":\"Tap the left side to jump, and again in the air. Hold the right side to slide under planks.\"," +
                                             "\"score\":0,\"best\":900,\"hearts\":3,\"leaves\":0,\"metres\":0,\"tempo\":1.00,\"pose\":\"Run\",\"y\":0.0,\"safe\":0.00,\"width\":390.0,\"height\":844.0,\"paused\":null,\"buttons\":{\"Sound\":[360,30,56,56],\"Pause\":[304,30,56,56]},"));
            // The first chunk begins 850.5 ahead, and he has run 4 in the frame that started the run. Each obstacle says
            // where it begins and ends, and the room under and over it.
            Assert.That(text, Does.EndWith("\"things\":[[\"Snail\",1111.1,1180.2,0.0,69.1],[\"Plant\",1545.8,1614.9,0.0,137.2],[\"Plank\",1950.8,2089.0,116.1,308.3]]}"));
        }
        finally
        {
            Thread.CurrentThread.CurrentCulture = before;
        }
    }

    [Test]
    public void ItFollowsTheRun()
    {
        var stage = Start(touch: false);
        for (var frame = 0; frame < 285; frame++) stage.Advance(1f / 60f, default, press: false);

        var text = Probe.Describe(stage, View);

        // After 4.75 seconds he is 1149 along. Seven leaves begin before that, and he walked into the snail 0.2 seconds ago.
        Assert.That(text, Does.Contain("\"howTo\":\"Space or left click to jump, and again in the air. Hold ↓ or right click to slide under planks.\""));
        Assert.That(text, Does.Contain("\"score\":700,\"best\":900,\"hearts\":2,\"leaves\":7,\"metres\":22,\"tempo\":1.00,\"pose\":\"Run\",\"y\":0.0,\"safe\":0.4"));
        Assert.That(text, Does.Match("\"things\":\\[\\[\"Snail\",-3\\d\\.\\d,3\\d\\.\\d,0\\.0,69\\.1\\],"));
    }

    [Test]
    public void ItTellsWhereThePauseButtonsAre()
    {
        var stage = Start(touch: true);
        stage.Session.Halt();

        Assert.That(Probe.Describe(stage, View), Does.Contain("\"paused\":\"Menu\",").And.Contain("\"GoOn\":[195,").And.Contain("\"StartAgain\":[195,").And.Contain("\"Title\":[195,"));
    }
}
