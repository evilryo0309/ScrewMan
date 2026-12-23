using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>What lies on the ground between the runner and the horizon.</summary>
    public sealed class Track
    {
        /// <summary>Further than any screen shows.</summary>
        private const float Ahead = 1800f, Behind = 600f;

        private readonly List<Thing> things;
        private readonly Course course;

        public IReadOnlyList<Thing> Things => things;

        /// <summary>A map that is laid while he runs, and never ends.</summary>
        public Track(Dice dice)
        {
            things = new List<Thing>();
            course = new Course(dice);
            Follow(0f);
        }

        /// <summary>A map with only these things on it.</summary>
        public Track(IEnumerable<Thing> things) => this.things = new List<Thing>(things);

        /// <summary>Lays the map ahead of the runner and forgets it behind him.</summary>
        public void Follow(float distance)
        {
            course?.Lay(things, distance + Ahead);
            things.RemoveAll(thing => thing.X < distance - Behind);
        }
    }
}
