using System;
using System.Linq;
using Kit;

namespace ScrewMan
{
    /// <summary>Writes the game as JSON, so tools/play.mjs can play it in a real browser.</summary>
    public static class Probe
    {
        public static string Describe(Stage stage, in View view)
        {
            var session = stage.Session;
            var run = session.Run;
            var runner = run.Runner;
            // Each obstacle says where it begins and ends ahead of his middle, and how much room is under and over it.
            var things = run.Track.Things.Where(t => t.Kind != Kind.Leaf)
                .Select(t => FormattableString.Invariant($"[\"{t.Kind}\",{t.Left - runner.Distance:0.0},{t.Right - runner.Distance:0.0},{t.Bottom:0.0},{t.Top:0.0}]"));
            return FormattableString.Invariant($"{{\"step\":\"{session.Flow.Step}\",\"howTo\":\"{stage.HowTo.Jump} {stage.HowTo.Slide}\",") +
                   FormattableString.Invariant($"\"score\":{session.Score.Now},\"best\":{session.Score.Best},\"hearts\":{run.Hearts},\"leaves\":{run.Leaves},\"metres\":{run.Metres},") +
                   FormattableString.Invariant($"\"tempo\":{stage.Rush + Tempo.Slow:0.00},\"pose\":\"{runner.Pose}\",\"y\":{runner.Y:0.0},\"safe\":{run.Safe:0.00},") +
                   FormattableString.Invariant($"\"width\":{stage.Field.Width:0.0},\"height\":{stage.Field.Height:0.0},") +
                   PauseProbe.Describe(session.Pause, stage.Words.Pause, view, session.CanPause) +
                   FormattableString.Invariant($",\"things\":[{string.Join(",", things)}]}}");
        }
    }
}
