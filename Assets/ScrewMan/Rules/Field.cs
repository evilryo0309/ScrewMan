using System;

namespace ScrewMan
{
    /// <summary>
    /// The size of the playing field, in the units of the style sheet: 960 x 540 on a desktop, 390 x 844 on a phone, and
    /// about 844 x 346 on a phone held sideways. Y points down.
    /// </summary>
    public sealed class Field
    {
        private enum Shape { Wide, Tall, Low }

        private const float WideHeight = 540f, NarrowestWide = 760f, WidestWide = 1200f;
        private const float TallWidth = 390f, ShortestTall = 760f, TallestTall = 844f;
        // A unit of the low field is about one pixel. A window of less height than LowUnder gets it.
        private const float LowUnder = 480f, LowestLow = 320f, HighestLow = 400f, NarrowestLow = 620f;
        /// <summary>How much of the low field lies under the rim, for the score and what each thumb does.</summary>
        private const float LowFace = 86f;
        /// <summary>How much track shows ahead of him at least. At double speed that is 1.24 seconds to see what comes, as on the old screen.</summary>
        private const float SeenAhead = 600f;
        /// <summary>Room for his head at the top of a second jump, and for the bend of the dial under him.</summary>
        private const float SeenAbove = 388f, OverHead = 15f;

        public readonly bool Tall;
        /// <summary>True for a phone held sideways, which is wide and has little height.</summary>
        public readonly bool Low;
        public readonly float Width, Height;

        /// <summary>Height of the top of the dial. The runner's ground is its rim.</summary>
        public readonly float Rim;
        public readonly float Radius;
        /// <summary>Where the runner stays while the dial turns under him.</summary>
        public readonly float RunnerX;
        /// <summary>Field units for each unit of the track. A narrow screen shows the track smaller, to see as far ahead, and a low one to see as high.</summary>
        public readonly float Zoom;

        private Field(Shape shape, float width, float height)
        {
            Tall = shape == Shape.Tall;
            Low = shape == Shape.Low;
            Width = width;
            Height = height;
            // On a phone the dial is tall enough for two thumbs to rest on it. Held sideways it has no height for that, and
            // a flatter dial keeps the ground in sight at both ends.
            Rim = Low ? height - LowFace : height * (Tall ? 0.64f : 0.79f);
            Radius = width * (Low ? 2.4f : Tall ? 1.44f : 1.6f);
            // The old game kept him 34% of the way across. A phone has no room for that.
            RunnerX = width * (Tall ? 0.18f : 0.34f);
            Zoom = Math.Min(1f, (width - RunnerX) / SeenAhead);
            if (Low) Zoom = Math.Min(Zoom, (Rim - OverHead) / SeenAbove);
        }

        /// <summary>The field that fills a window of this size, or comes closest to it.</summary>
        /// <param name="width">In pixels of the page, not of the screen: a phone packs two or three of those into one.</param>
        public static Field Fit(float width, float height)
        {
            var shape = width / height;
            if (shape < 1f)
            {
                var tall = Math.Clamp(TallWidth / shape, ShortestTall, TallestTall);
                return new Field(Shape.Tall, Math.Max(TallWidth, tall * shape), tall);
            }
            if (height >= LowUnder) return new Field(Shape.Wide, Math.Clamp(WideHeight * shape, NarrowestWide, WidestWide), WideHeight);
            var low = Math.Clamp(height, LowestLow, HighestLow);
            return new Field(Shape.Low, Math.Clamp(low * shape, NarrowestLow, WidestWide), low);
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
