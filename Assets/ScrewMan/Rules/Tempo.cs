using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>
    /// The swing of the 2015 game: every 5 to 10 seconds the whole run goes to double speed, or back. It counts real
    /// seconds, so a fast stretch lasts as long as a slow one.
    /// </summary>
    public sealed class Tempo
    {
        public const float Slow = 1f, Fast = 2f;
        public const float ShortestHold = 5f, LongestHold = 10f;
        public const float ChangeFor = 0.7f;
        /// <summary>How long before the speed doubles the player is told.</summary>
        public const float WarnFor = 1f;

        private readonly Dice dice;
        private float hold, age;
        private bool changing, toFast, warned;

        /// <summary>How fast the game's clock runs, from 1 to 2.</summary>
        public float Scale { get; private set; } = Slow;

        public Tempo(Dice dice)
        {
            this.dice = dice;
            hold = NextHold();
        }

        public void Tick(float dt, List<Happening> log)
        {
            age += dt;
            if (!changing)
            {
                if (!toFast && !warned && age >= hold - WarnFor)
                {
                    warned = true;
                    log.Add(new Happening(What.FasterSoon));
                }
                if (age < hold) return;
                age -= hold;
                changing = true;
                toFast = !toFast;
                log.Add(new Happening(toFast ? What.Faster : What.Slower));
            }
            var share = Curve.Iris(age / ChangeFor);
            Scale = toFast ? Curve.Mix(Slow, Fast, share) : Curve.Mix(Fast, Slow, share);
            if (age < ChangeFor) return;
            age -= ChangeFor;
            changing = warned = false;
            hold = NextHold();
        }

        private float NextHold() => Curve.Mix(ShortestHold, LongestHold, dice.Next());
    }
}
