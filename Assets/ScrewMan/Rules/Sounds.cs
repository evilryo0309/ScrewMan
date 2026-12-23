using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    /// <summary>All sound in the game, written as notes. No sound file is needed.</summary>
    public static class Sounds
    {
        private static readonly IReadOnlyDictionary<What, Sound> All = new Dictionary<What, Sound>
        {
            [What.Jumped] = new Sound(0.2f, new Note(Timbre.Triangle, 0f, 0.18f, 260f, 620f, 0.24f)),
            [What.JumpedAgain] = new Sound(0.22f,
                new Note(Timbre.Triangle, 0f, 0.2f, 390f, 930f, 0.22f),
                new Note(Timbre.Sine, 0.04f, 0.16f, 780f, 1560f, 0.08f)),
            [What.Landed] = new Sound(0.1f,
                new Note(Timbre.Sine, 0f, 0.09f, 150f, 70f, 0.3f),
                new Note(Timbre.Noise, 0f, 0.03f, 2600f, volume: 0.1f)),
            // The thread rasping over the ground.
            [What.Slid] = new Sound(0.34f,
                new Note(Timbre.Noise, 0f, 0.32f, 2400f, 900f, 0.16f),
                new Note(Timbre.Square, 0f, 0.3f, 120f, 84f, 0.06f)),
            // Leaves come eight to a second, so each one is short and soft.
            [What.LeafTaken] = new Sound(0.16f,
                new Note(Timbre.Triangle, 0f, 0.05f, 1318.5f, volume: 0.12f),
                new Note(Timbre.Triangle, 0.04f, 0.12f, 1760f, volume: 0.13f)),
            [What.Hurt] = new Sound(0.3f,
                new Note(Timbre.Noise, 0f, 0.16f, 1200f, 400f, 0.34f),
                new Note(Timbre.Square, 0f, 0.26f, 220f, 110f, 0.16f)),
            [What.Died] = new Sound(0.5f,
                new Note(Timbre.Noise, 0f, 0.3f, 1400f, 300f, 0.45f),
                new Note(Timbre.Sine, 0f, 0.45f, 190f, 42f, 0.55f),
                new Note(Timbre.Triangle, 0f, 0.4f, 1760f, 1700f, 0.12f)),
            // Two ticks, then the sweep up when the speed doubles.
            [What.FasterSoon] = new Sound(0.6f,
                new Note(Timbre.Triangle, 0f, 0.1f, 880f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.3f, 0.1f, 880f, volume: 0.2f)),
            [What.Faster] = new Sound(0.7f,
                new Note(Timbre.Triangle, 0f, 0.66f, 440f, 1320f, 0.22f),
                new Note(Timbre.Noise, 0f, 0.5f, 900f, 4200f, 0.07f)),
            [What.Slower] = new Sound(0.7f, new Note(Timbre.Triangle, 0f, 0.66f, 1320f, 440f, 0.16f)),
            [What.RunBegan] = new Sound(0.5f,
                new Note(Timbre.Triangle, 0f, 0.12f, 392f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.12f, 0.34f, 587.3f, volume: 0.22f)),
            [What.RunOver] = new Sound(1.4f,
                new Note(Timbre.Triangle, 0.4f, 0.3f, 440f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.58f, 0.3f, 349.2f, volume: 0.2f),
                new Note(Timbre.Triangle, 0.76f, 0.6f, 261.6f, volume: 0.26f)),
        };

        public static readonly Sound Music = Compose();

        public static Sound For(What what) => All[what];

        /// <summary>Eight bars at 150 beats a minute: a running bass, a hi-hat, and a tune over it.</summary>
        private static Sound Compose()
        {
            const float beat = 0.4f, eighth = beat / 2f;
            // C G Am F C G F G, as the bass note of each bar.
            var bass = new[] { 130.8f, 98f, 110f, 87.3f, 130.8f, 98f, 87.3f, 98f };
            const float c = 523.3f, d = 587.3f, e = 659.3f, f = 698.5f, g = 784f, a = 880f, b = 493.9f, low = 392f;
            // Eight notes in each bar. A zero is a rest.
            var tune = new[]
            {
                e, 0f, g, e, 0f, c, d, e, d, 0f, b, d, 0f, low, b, d,
                c, 0f, e, a, 0f, g, e, c, f, 0f, a, g, f, e, d, c,
                e, 0f, g, e, 0f, c, d, e, g, 0f, d, b, 0f, low, b, d,
                f, e, 0f, c, a, g, 0f, f, g, 0f, d, 0f, b, d, g, 0f,
            };
            var notes = new List<Note>();
            for (var step = 0; step < tune.Length; step++)
            {
                var at = step * eighth;
                var root = bass[step / 8];
                notes.Add(new Note(Timbre.Triangle, at, 0.17f, step % 2 == 0 ? root : root * 2f, volume: 0.28f));
                if (step % 4 == 0) notes.Add(new Note(Timbre.Sine, at, 0.14f, 140f, 45f, 0.4f));
                if (step % 4 == 2) notes.Add(new Note(Timbre.Noise, at, 0.07f, 3400f, 2200f, 0.12f));
                notes.Add(new Note(Timbre.Noise, at + eighth / 2f, 0.02f, 8000f, volume: 0.07f));
                if (tune[step] > 0f) notes.Add(new Note(Timbre.Square, at, 0.18f, tune[step], volume: 0.06f));
            }
            return new Sound(tune.Length * eighth, notes.ToArray());
        }
    }
}
