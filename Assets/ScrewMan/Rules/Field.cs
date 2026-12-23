using System;

namespace ScrewMan
{
    /// <summary>The size of the playing field, in the units of the style sheet: 960 x 540 on a desktop, 390 x 844 on a phone. Y points down.</summary>
    public sealed class Field
    {
        private const float WideHeight = 540f, NarrowestWide = 760f, WidestWide = 1200f;
        private const float TallWidth = 390f, ShortestTall = 760f, TallestTall = 844f;
        /// <summary>How much track shows ahead of him at least. At double speed that is 1.24 seconds to see what comes, as on the old screen.</summary>
        private const float SeenAhead = 600f;

        public readonly bool Tall;
        public readonly float Width, Height;

        /// <summary>Height of the top of the dial. The runner's ground is its rim.</summary>
        public readonly float Rim;
        public readonly float Radius;
        /// <summary>Where the runner stays while the dial turns under him.</summary>
        public readonly float RunnerX;
        /// <summary>Field units for each unit of the track. A narrow screen shows the track smaller, to see as far ahead.</summary>
        public readonly float Zoom;

        private Field(bool tall, float width, float height)
        {
            Tall = tall;
            Width = width;
            Height = height;
            // On a phone the dial is tall enough for two thumbs to rest on it.
            Rim = height * (tall ? 0.64f : 0.79f);
            Radius = width * (tall ? 1.44f : 1.6f);
            // The old game kept him 34% of the way across. A phone has no room for that.
            RunnerX = width * (tall ? 0.18f : 0.34f);
            Zoom = Math.Min(1f, (width - RunnerX) / SeenAhead);
        }

        /// <summary>The field that fills a window of this shape, or comes closest to it.</summary>
        public static Field Fit(float pixelWidth, float pixelHeight)
        {
            var shape = pixelWidth / pixelHeight;
            if (shape >= 1f) return new Field(false, Math.Clamp(WideHeight * shape, NarrowestWide, WidestWide), WideHeight);
            var height = Math.Clamp(TallWidth / shape, ShortestTall, TallestTall);
            return new Field(true, Math.Max(TallWidth, height * shape), height);
        }

        /// <summary>How far around the dial something is, from the top, when it lies this far ahead of the runner on the track.</summary>
        public float TurnAt(float ahead) => (float)Math.Asin((RunnerX - Width / 2f) / Radius) + ahead * Zoom / Radius;

        /// <summary>Puts a point of the track on the dial, turned to stand on the rim.</summary>
        public void Place(float ahead, float height, out float x, out float y, out float turn)
        {
            turn = TurnAt(ahead);
            var far = Radius + height * Zoom;
            x = Width / 2f + (float)Math.Sin(turn) * far;
            y = Rim + Radius - (float)Math.Cos(turn) * far;
        }
    }
}
