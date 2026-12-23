using System;

namespace ScrewMan
{
    public enum Kind { Leaf, Snail, Plant, Plank }

    /// <summary>One thing on the track: a leaf to take, or one of the three things that cost a heart.</summary>
    public sealed class Thing
    {
        public const float LeafRadius = 0.064f * Runner.Unit, SnailRadius = 0.128f * Runner.Unit;
        public const float PlantWidth = 0.256f * Runner.Unit, PlantHeight = 0.508f * Runner.Unit;
        public const float PlankWidth = 0.512f * Runner.Unit, PlankHeight = 0.712f * Runner.Unit;

        public readonly Kind Kind;
        /// <summary>Its middle: the distance along the track, and the height above the ground.</summary>
        public readonly float X, Y;
        public readonly float HalfWidth, HalfHeight;

        /// <summary>True for a leaf that is gone.</summary>
        public bool Taken { get; internal set; }
        /// <summary>True once it has cost a heart, or was touched while he was safe. It cannot hurt again.</summary>
        public bool Spent { get; internal set; }

        public float Left => X - HalfWidth;
        public float Right => X + HalfWidth;
        public float Bottom => Y - HalfHeight;
        public float Top => Y + HalfHeight;
        /// <summary>A leaf and a snail are round. A plant and a plank are boxes.</summary>
        public bool Round => Kind == Kind.Leaf || Kind == Kind.Snail;

        public Thing(Kind kind, float x, float y)
        {
            Kind = kind;
            X = x;
            Y = y;
            HalfWidth = (kind == Kind.Leaf ? LeafRadius * 2f : kind == Kind.Snail ? SnailRadius * 2f : kind == Kind.Plant ? PlantWidth : PlankWidth) / 2f;
            HalfHeight = Round ? HalfWidth : (kind == Kind.Plant ? PlantHeight : PlankHeight) / 2f;
        }

        public static Thing Leaf(float x, float y) => new Thing(Kind.Leaf, x, y);
        public static Thing Snail(float x) => new Thing(Kind.Snail, x, SnailRadius);
        public static Thing Plant(float x) => new Thing(Kind.Plant, x, PlantHeight / 2f);
        /// <summary>A plank hangs. <paramref name="bottom"/> is how much room it leaves over the ground.</summary>
        public static Thing Plank(float x, float bottom) => new Thing(Kind.Plank, x, bottom + PlankHeight / 2f);

        /// <summary>True when the runner's body reaches into it.</summary>
        public bool Touches(Runner runner)
        {
            var aside = Math.Abs(runner.Distance - X) - Runner.Width / 2f;
            var nearestY = Math.Clamp(Y, runner.Y, runner.Top);
            if (!Round) return aside < HalfWidth && Math.Abs(nearestY - Y) < HalfHeight;
            aside = Math.Max(0f, aside);
            return aside * aside + (nearestY - Y) * (nearestY - Y) < HalfWidth * HalfWidth;
        }
    }
}
