using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>All a look needs to draw one frame: the session, and what recent events still show.</summary>
    public sealed class Stage
    {
        /// <summary>The year of the first version. The dial shows it on the title.</summary>
        public const int FirstYear = 2015;

        public const float HurtStop = 0.03f, DeathStop = 0.08f;

        private const float KeepEffects = 2.6f, ShakeFor = 0.28f, HurtShake = 0.4f;

        private readonly Moments<Happening> effects = new Moments<Happening>(KeepEffects);
        private readonly HitStop stop = new HitStop();
        private float sinceShake = ShakeFor, shake;

        public readonly Session Session;
        public readonly Words Words;
        /// <summary>True when the player asked the system for reduced motion.</summary>
        public readonly bool Calm;

        public readonly Odometer Digits = new Odometer(FirstYear);

        public Field Field { get; set; }

        /// <summary>Seconds since the page opened.</summary>
        public float Clock { get; private set; }

        /// <summary>True for a player who uses a finger, false for one with keys or a mouse.</summary>
        public bool Touch { get; set; }
        /// <summary>The two lines that explain the controls this player has: how to jump, and how to slide.</summary>
        public (string Jump, string Slide) HowTo => Touch ? (Words.JumpByTouch, Words.SlideByTouch) : (Words.JumpByKeys, Words.SlideByKeys);
        public bool Muted { get; set; }
        /// <summary>The button of the pause screen that a finger is on.</summary>
        public PauseChoice? PauseDown { get; set; }

        public IReadOnlyList<Moment<Happening>> Effects => effects.All;

        /// <summary>How far the tempo is up, from 0 at normal speed to 1 at double speed. It stays where it was when a run ends.</summary>
        public float Rush => Session.Flow.Step == FlowStep.Title ? 0f : Session.Tempo.Scale - Tempo.Slow;

        /// <summary>1 right after the last heart went, less after a hit, 0 once the screen is still again.</summary>
        public float Shake
        {
            get
            {
                var left = 1f - Curve.Clamp01(sinceShake / ShakeFor);
                return shake * left * left;
            }
        }

        public Stage(Session session, Words words, bool calm)
        {
            Session = session;
            Words = words;
            Calm = calm;
        }

        /// <param name="choice">What the player chose on the pause screen in this frame.</param>
        public void Advance(float dt, in Controls controls, bool press, PauseChoice? choice = null)
        {
            if (Session.Pause.IsOn)
            {
                Session.Advance(dt, controls, press, choice);
                if (Session.Pause.IsOn || choice == PauseChoice.GoOn) return;
                effects.Clear();
                sinceShake = ShakeFor;
                Answer();
                return;
            }
            Clock += dt;
            sinceShake += dt;
            effects.Tick(dt);
            Digits.Tick(dt);

            Session.Advance(stop.Pass(dt), controls, press);
            Answer();
        }

        private void Answer()
        {
            foreach (var happening in Session.Happenings)
            {
                effects.Add(happening);
                if (happening.What == What.Hurt) Jolt(HurtStop, HurtShake);
                if (happening.What == What.Died) Jolt(DeathStop, 1f);
            }
            Digits.Show(Session.Flow.Step == FlowStep.Title ? FirstYear : Session.Score.Now);
        }

        // A player who asked for less motion gets no stop and no shake.
        private void Jolt(float seconds, float strength)
        {
            if (Calm) return;
            stop.Hold(seconds);
            shake = strength;
            sinceShake = 0f;
        }
    }
}
