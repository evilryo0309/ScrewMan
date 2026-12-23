using System;
using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>A whole visit: the title, one run after another, and the score.</summary>
    public sealed class Session
    {
        private const float Step = 1f / 120f;
        private const float LongestFrame = 0.1f;

        private readonly Dice dice;
        private readonly List<Happening> happenings = new List<Happening>();

        private float owed;
        private bool letGo, jumpHeld, jumpOwed;

        public LevelFlow Flow { get; } = new LevelFlow(1);
        public ScoreBoard Score { get; }
        public Run Run { get; private set; } = new Run(new Track(new Thing[0]));
        public Tempo Tempo { get; private set; }

        /// <summary>What happened during the last <see cref="Advance"/>.</summary>
        public IReadOnlyList<Happening> Happenings => happenings;

        public Session(uint seed, int best)
        {
            dice = new Dice(seed);
            Score = new ScoreBoard(best);
            Tempo = new Tempo(dice);
        }

        public void Advance(float dt, in Controls controls, bool press)
        {
            dt = Math.Min(dt, LongestFrame);
            happenings.Clear();
            Flow.Tick(dt);
            if (press && Flow.Press()) Begin();
            // The press that starts a run is not a jump, so nothing counts until the player lets go.
            if (!controls.Jump && !controls.Slide) letGo = true;
            var playing = letGo && Flow.Step == FlowStep.Playing;
            // The run hears of a press once, in its next step. So a tap that begins and ends between two steps still is
            // a jump, and so is a second tap that follows the first without a step in between.
            if (playing && controls.Jump && !jumpHeld) jumpOwed = true;
            jumpHeld = controls.Jump;
            RunOn(dt, playing ? controls : default);
        }

        private void Begin()
        {
            Run = new Run(new Track(dice));
            Tempo = new Tempo(dice);
            Score.ReturnTo(0);
            owed = 0f;
            letGo = jumpOwed = false;
            happenings.Add(new Happening(What.RunBegan));
        }

        private void RunOn(float dt, in Controls controls)
        {
            owed += dt;
            while (owed >= Step)
            {
                owed -= Step;
                var playing = Flow.Step == FlowStep.Playing;
                var from = happenings.Count;
                if (playing) Tempo.Tick(Step, happenings);
                Run.Step(Step * (playing ? Tempo.Scale : Tempo.Slow), new Controls(jumpOwed, controls.Slide), happenings);
                jumpOwed = false;
                // On the title he runs for show, so nothing is told.
                if (Flow.Step == FlowStep.Title) happenings.Clear();
                if (!playing) continue;
                for (var i = from; i < happenings.Count; i++) Score.Add(happenings[i].Points);
                if (Run.Over) End();
            }
        }

        private void End()
        {
            Flow.Lose();
            happenings.Add(new Happening(What.RunOver, Run.Runner.Distance, Run.Runner.Y));
        }
    }
}
