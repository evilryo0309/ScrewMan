using System.Collections.Generic;

namespace ScrewMan
{
    /// <summary>One hand-built piece of the map.</summary>
    public sealed class Chunk
    {
        private readonly Thing[] things;

        public readonly float Length;

        internal Chunk(float length, Thing[] obstacles, float[] leaves)
        {
            Length = length * Runner.Unit;
            things = new Thing[obstacles.Length + leaves.Length / 2];
            obstacles.CopyTo(things, 0);
            for (var i = 0; i < leaves.Length; i += 2) things[obstacles.Length + i / 2] = Thing.Leaf(leaves[i] * Runner.Unit, leaves[i + 1] * Runner.Unit);
        }

        /// <summary>A fresh copy of everything in the chunk, with the chunk starting at this distance.</summary>
        public IEnumerable<Thing> Lay(float at)
        {
            foreach (var thing in things) yield return new Thing(thing.Kind, at + thing.X, thing.Y);
        }
    }

    /// <summary>
    /// The six chunks of the 2015 map, as they were measured in the old build. Each place is the middle of a thing, in
    /// the old game's units: first how far from the start of the chunk, then how high above the ground. Leaves come in
    /// pairs of numbers.
    /// </summary>
    public static class Chunks
    {
        public static readonly IReadOnlyList<Chunk> All = new[]
        {
            new Chunk(5.31f,
                new[] { Snail(1.108f, 0.128f), Plant(2.718f, 0.254f), Plank(4.346f, 0.786f) },
                new[]
                {
                    0.064f, 0.203f, 0.265f, 0.203f, 0.456f, 0.203f, 0.644f, 0.198f, 0.831f, 0.203f, 0.898f, 0.356f, 1.066f, 0.452f, 1.263f, 0.361f,
                    1.373f, 0.212f, 1.574f, 0.212f, 1.751f, 0.212f, 1.924f, 0.212f, 2.105f, 0.212f, 2.292f, 0.212f, 2.442f, 0.212f, 2.486f, 0.393f,
                    2.517f, 0.649f, 2.673f, 0.78f, 2.885f, 0.774f, 3.01f, 0.631f, 3.066f, 0.4f, 3.128f, 0.213f, 3.334f, 0.213f, 3.512f, 0.213f,
                    3.675f, 0.213f, 3.839f, 0.213f, 3.995f, 0.213f, 4.166f, 0.213f, 4.321f, 0.213f, 4.463f, 0.213f, 4.595f, 0.213f, 4.766f, 0.213f,
                    4.915f, 0.213f, 5.115f, 0.213f,
                }),
            new Chunk(5.31f,
                new[] { Snail(0.888f, 0.139f), Plank(2.164f, 0.746f), Plank(2.676f, 0.746f), Plant(3.928f, 0.262f) },
                new[]
                {
                    0.254f, 0.094f, 0.284f, 0.261f, 0.334f, 0.433f, 0.404f, 0.606f, 0.484f, 0.755f, 0.634f, 0.826f, 0.794f, 0.885f, 0.974f, 0.864f,
                    1.124f, 0.754f, 1.274f, 0.645f, 1.404f, 0.505f, 1.544f, 0.348f, 1.721f, 0.233f, 1.952f, 0.22f, 2.166f, 0.233f, 2.359f, 0.22f,
                    2.589f, 0.22f, 2.804f, 0.22f, 3.027f, 0.22f, 3.243f, 0.228f, 3.462f, 0.26f, 3.611f, 0.438f, 3.799f, 0.633f, 3.955f, 0.779f,
                    4.129f, 0.674f, 4.331f, 0.554f, 4.342f, 0.363f, 4.514f, 0.268f,
                }),
            new Chunk(5.23f,
                new[] { Snail(0.853f, 0.128f), Snail(1.108f, 0.128f), Snail(1.866f, 0.128f), Plant(3.453f, 0.254f), Plank(4.346f, 0.786f) },
                new[]
                {
                    0.079f, 0.19f, 0.292f, 0.19f, 0.487f, 0.291f, 0.669f, 0.455f, 0.837f, 0.662f, 1.031f, 0.665f, 1.215f, 0.662f, 1.323f, 0.467f,
                    1.371f, 0.288f, 1.533f, 0.266f, 1.679f, 0.305f, 1.818f, 0.397f, 1.983f, 0.331f, 2.105f, 0.199f, 2.292f, 0.199f, 2.442f, 0.199f,
                    2.486f, 0.38f, 2.538f, 0.602f, 2.673f, 0.767f, 2.885f, 0.761f, 3.01f, 0.618f, 3.066f, 0.387f, 3.128f, 0.2f, 3.675f, 0.2f,
                    3.839f, 0.2f, 3.995f, 0.2f, 4.166f, 0.2f, 4.321f, 0.2f, 4.463f, 0.2f, 4.595f, 0.2f, 4.766f, 0.2f, 4.915f, 0.2f,
                    5.115f, 0.2f,
                }),
            new Chunk(5.23f,
                new[] { Snail(0.753f, 0.128f), Plant(0.853f, 0.254f), Snail(1.007f, 0.128f), Snail(1.793f, 0.128f), Plant(1.893f, 0.254f), Snail(2.047f, 0.128f), Snail(2.957f, 0.128f), Plant(3.057f, 0.254f), Snail(3.211f, 0.128f), Plank(4.346f, 0.786f) },
                new[]
                {
                    0.527f, 0.414f, 0.571f, 0.595f, 0.602f, 0.851f, 0.758f, 0.982f, 0.97f, 0.976f, 1.095f, 0.833f, 1.151f, 0.602f, 1.213f, 0.415f,
                    1.6f, 0.414f, 1.644f, 0.595f, 1.675f, 0.851f, 1.831f, 0.982f, 2.043f, 0.976f, 2.168f, 0.833f, 2.224f, 0.602f, 2.286f, 0.415f,
                    2.748f, 0.414f, 2.792f, 0.595f, 2.823f, 0.851f, 2.979f, 0.982f, 3.191f, 0.976f, 3.316f, 0.833f, 3.372f, 0.602f, 3.434f, 0.415f,
                    3.675f, 0.2f, 3.839f, 0.2f, 3.995f, 0.2f, 4.166f, 0.2f, 4.321f, 0.2f, 4.463f, 0.2f, 4.595f, 0.2f, 4.766f, 0.2f,
                    4.915f, 0.2f, 5.115f, 0.2f,
                }),
            new Chunk(6.41f,
                new[] { Snail(1.108f, 0.128f), Snail(2.186f, 0.128f), Snail(3.244f, 0.128f), Snail(4.263f, 0.128f), Snail(5.268f, 0.128f) },
                new[]
                {
                    0.831f, 0.203f, 0.898f, 0.356f, 1.066f, 0.452f, 1.263f, 0.361f, 1.373f, 0.212f, 1.909f, 0.203f, 1.976f, 0.356f, 2.144f, 0.452f,
                    2.341f, 0.361f, 2.451f, 0.212f, 2.967f, 0.203f, 3.034f, 0.356f, 3.202f, 0.452f, 3.399f, 0.361f, 3.509f, 0.212f, 3.986f, 0.203f,
                    4.053f, 0.356f, 4.221f, 0.452f, 4.418f, 0.361f, 4.528f, 0.212f, 4.994f, 0.203f, 5.064f, 0.356f, 5.224f, 0.452f, 5.424f, 0.361f,
                    5.534f, 0.212f,
                }),
            new Chunk(7.45f,
                new[] { Snail(0.75f, 0.128f), Plank(1.842f, 0.708f), Plant(2.718f, 0.254f), Plank(3.683f, 0.708f), Plant(4.559f, 0.254f), Plank(5.526f, 0.708f), Plant(6.408f, 0.254f) },
                new[]
                {
                    -0.294f, 0.203f, -0.093f, 0.203f, 0.098f, 0.203f, 0.286f, 0.198f, 0.473f, 0.203f, 0.54f, 0.356f, 0.708f, 0.452f, 0.905f, 0.361f,
                    1.015f, 0.212f, 1.216f, 0.212f, 1.393f, 0.212f, 1.566f, 0.212f, 1.747f, 0.212f, 1.935f, 0.212f, 2.115f, 0.212f, 2.292f, 0.212f,
                    2.442f, 0.212f, 2.486f, 0.393f, 2.517f, 0.649f, 2.673f, 0.78f, 2.885f, 0.774f, 3.01f, 0.631f, 3.066f, 0.4f, 3.128f, 0.213f,
                    3.364f, 0.203f, 3.588f, 0.212f, 3.776f, 0.212f, 3.956f, 0.212f, 4.133f, 0.212f, 4.283f, 0.212f, 4.327f, 0.393f, 4.358f, 0.649f,
                    4.514f, 0.78f, 4.726f, 0.774f, 4.851f, 0.631f, 4.907f, 0.4f, 4.969f, 0.213f, 5.214f, 0.203f, 5.434f, 0.212f, 5.624f, 0.212f,
                    5.804f, 0.212f, 5.984f, 0.212f, 6.134f, 0.212f, 6.174f, 0.393f, 6.204f, 0.649f, 6.364f, 0.78f, 6.574f, 0.774f, 6.694f, 0.631f,
                    6.754f, 0.4f, 6.814f, 0.213f,
                }),
        };

        private static Thing Snail(float x, float y) => Place(Kind.Snail, x, y);
        private static Thing Plant(float x, float y) => Place(Kind.Plant, x, y);
        private static Thing Plank(float x, float y) => Place(Kind.Plank, x, y);
        private static Thing Place(Kind kind, float x, float y) => new Thing(kind, x * Runner.Unit, y * Runner.Unit);
    }
}
