using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>Joins the six chunks end to end, in an order nobody knows, for as long as he runs.</summary>
    public sealed class Course
    {
        /// <summary>Where the first chunk begins, as in 2015: just past the right edge of the old screen.</summary>
        public const float FirstAt = 3.15f * Runner.Unit;

        private readonly Dice dice;
        private float end = FirstAt;
        private bool begun;

        public Course(Dice dice) => this.dice = dice;

        /// <summary>
        /// Which chunk comes next. The old game took a number from 0 to 99 and its rest after dividing by 6, so the
        /// first four chunks come up 17 times in 100 and the last two 16 times.
        /// </summary>
        public static int Pick(Dice dice) => dice.Pick(100) % Chunks.All.Count;

        internal void Lay(List<Thing> things, float until)
        {
            while (end < until)
            {
                // Every run opens with the first chunk, which shows each of the three obstacles once.
                var chunk = Chunks.All[begun ? Pick(dice) : 0];
                begun = true;
                things.AddRange(chunk.Lay(end));
                end += chunk.Length;
            }
        }
    }
}
