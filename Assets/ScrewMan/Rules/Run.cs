using System;
using System.Collections.Generic;

namespace ScrewMan
{
    /// <summary>One run, from the first step to the last heart.</summary>
    public sealed class Run
    {
        public const int FullHearts = 3, LeafPoints = 100;
        /// <summary>After a hit nothing can hurt him for this long. The 2015 game had no such time, and one stumble into three things packed together ended a run.</summary>
        public const float SafeFor = 0.6f;
        public const float UnitsPerMetre = 50f;

        public Track Track { get; }
        public Runner Runner { get; } = new Runner();
        public int Hearts { get; private set; } = FullHearts;
        public int Leaves { get; private set; }
        /// <summary>Seconds of the game's clock until he can be hurt again.</summary>
        public float Safe { get; private set; }

        public bool Over => Hearts == 0;
        public int Metres => (int)(Runner.Distance / UnitsPerMetre);

        public Run(Track track) => Track = track;

        public void Step(float dt, in Controls controls, List<Happening> log)
        {
            if (Over) return;
            Track.Follow(Runner.Distance);
            Runner.Step(dt, controls, log);
            Safe = Math.Max(0f, Safe - dt);
            foreach (var thing in Track.Things)
            {
                if (Over || thing.Taken || thing.Spent || !thing.Touches(Runner)) continue;
                if (thing.Kind == Kind.Leaf) Take(thing, log);
                else Hit(thing, log);
            }
        }

        private void Take(Thing leaf, List<Happening> log)
        {
            leaf.Taken = true;
            Leaves++;
            log.Add(new Happening(What.LeafTaken, leaf.X, leaf.Y, LeafPoints));
        }

        private void Hit(Thing thing, List<Happening> log)
        {
            thing.Spent = true;
            if (Safe > 0f) return;
            Hearts--;
            Safe = SafeFor;
            if (Over) Runner.Fall();
            log.Add(new Happening(Over ? What.Died : What.Hurt, Runner.Distance, Runner.Y));
        }
    }
}
