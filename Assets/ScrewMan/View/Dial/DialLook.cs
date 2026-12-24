using Kit;
using UnityEngine;

namespace ScrewMan
{
    /// <summary>
    /// The dial: the round date dial of the portfolio site is the ground, and it turns under the runner. Amber is the
    /// player and what the player did. Bright purple is what takes a heart. What he has not touched yet is cream.
    /// </summary>
    [CreateAssetMenu(menuName = "Looks/Dial")]
    public sealed class DialLook : Look
    {
        private const float MarkEvery = 100f;
        private const int MarksToLabel = 5;
        /// <summary>The word stays from the warning until the speed has doubled.</summary>
        private const float FasterNewsFor = Tempo.WarnFor + Tempo.ChangeFor + 0.3f;
        /// <summary>He is on his back this long after his last heart.</summary>
        private const float TumbleFor = 0.27f;
        /// <summary>How high his hips are when he stands, and how tall he is above them.</summary>
        private const float Hip = 34f, HalfHeight = Runner.Height / 2f;

        /// <summary>How far each orbit ring is from the rim.</summary>
        private static readonly float[] Orbits = { 130f, 260f, 390f, 520f };

        [Tooltip("Anybody, 118% wide: the score and English titles.")]
        [SerializeField] private Font wide;
        [Tooltip("Anybody, 100% wide: the points of a leaf.")]
        [SerializeField] private Font narrow;
        [SerializeField] private Font serif;
        [SerializeField] private Font sans;

        public override void Draw(Painter painter, Stage stage)
        {
            var frame = new DialFrame(painter, stage);
            painter.Shapes.Push(frame.ShakeX, frame.ShakeY);
            DrawSky(frame);
            DrawDial(frame);
            foreach (var thing in frame.Run.Track.Things) DrawThing(frame, thing);
            foreach (var effect in stage.Effects) DrawEffect(frame, effect);
            DrawRunner(frame);
            DrawPoints(frame);
            painter.Shapes.Pop();

            DrawHearts(frame);
            DrawWords(frame);
            DrawIris(frame);
            DrawPanel(frame);
        }

        /// <summary>What every part of one frame needs.</summary>
        private readonly struct DialFrame
        {
            public readonly Painter Painter;
            public readonly Stage Stage;
            public readonly float ShakeX, ShakeY;

            public DialFrame(Painter painter, Stage stage)
            {
                Painter = painter;
                Stage = stage;
                ShakeX = Mathf.Sin(stage.Clock * 95f) * 7f * stage.Shake;
                ShakeY = Mathf.Cos(stage.Clock * 71f) * 7f * stage.Shake;
            }

            public Shapes Shapes => Painter.Shapes;
            public View View => Painter.View;
            public Field Field => Stage.Field;
            public Words Words => Stage.Words;
            public LevelFlow Flow => Stage.Session.Flow;
            public Run Run => Stage.Session.Run;
            public Runner Runner => Run.Runner;

            public float Middle => Field.Width / 2f;
            public float Center => Field.Rim + Field.Radius;
            /// <summary>The time for things that move on their own. It stands still for a player who wants less motion.</summary>
            public float Spin => Stage.Calm ? 0f : Stage.Clock;

            /// <summary>The unit for words, which keeps them readable on a small screen.</summary>
            public float Unit => View.Unit;
            /// <summary>Where the big words go: in the sky, over his head. A low sky has room for them only beside him.</summary>
            public float WordsX => Field.Low ? (Field.RunnerX + Field.Width) / 2f + 20f : Middle;
            public float WordsY => Field.Low ? 56f * Unit : Field.Tall ? Field.Rim - 300f * Unit : 92f;
            public float WordsRoom => Field.Low ? 2f * Mathf.Min(WordsX - Field.RunnerX - 45f, Field.Width - WordsX - 20f) : Field.Width - 40f;

            /// <summary>Draws the next shapes in units of the track, on a spot of the track. Pop when done.</summary>
            public void PushOnTrack(float distance, float height, float lean = 0f)
            {
                Field.Place(distance - Runner.Distance, height, out var x, out var y, out var turn);
                Shapes.Push(x, y, turn + lean, Field.Zoom);
            }

            public bool Shows(float distance, float margin)
            {
                Field.Place(distance - Runner.Distance, 0f, out var x, out _, out _);
                return x > View.Left - margin && x < View.Right + margin;
            }
        }

        private static void DrawSky(in DialFrame frame)
        {
            var (shapes, view, field) = (frame.Shapes, frame.View, frame.Field);
            shapes.Poly(DialInk.Night, view.Left - 9f, view.Top - 9f, view.Right + 9f, view.Top - 9f, view.Right + 9f, view.Bottom + 9f, view.Left - 9f, view.Bottom + 9f);
            foreach (var up in Orbits) shapes.Ring(frame.Middle, frame.Center, field.Radius + up, 1f, DialInk.Orbit);

            // Two layers of stars pass at 0.286 and 0.143 of the speed of the ground, as the two backdrops of 2015 did.
            // At double speed they draw out into streaks.
            float width = view.Right - view.Left + 20f, height = field.Rim - view.Top;
            var streak = frame.Stage.Calm || frame.Flow.Step != FlowStep.Playing ? 0f : frame.Stage.Rush * 26f;
            for (var i = 0; i < 40; i++)
            {
                var near = i % 3 == 0;
                var pace = near ? 0.286f : 0.143f;
                var x = Mathf.Repeat(Curve.Scatter(i) - frame.Runner.Distance * field.Zoom * pace / width, 1f) * width - width / 2f;
                var y = view.Top + Curve.Scatter(i, 2) * height + x * x / (2f * field.Radius);
                var size = near ? 1.8f : 1.2f;
                if (streak > 0.5f) shapes.Line(frame.Middle + x, y, frame.Middle + x + streak * pace * 3.5f, y, size * 1.4f, DialInk.Tick);
                else shapes.Disc(frame.Middle + x, y, size, DialInk.Tick);
            }
        }

        private void DrawDial(in DialFrame frame)
        {
            var (shapes, field) = (frame.Shapes, frame.Field);
            float x = frame.Middle, y = frame.Center, radius = field.Radius;
            var half = Mathf.Asin(Mathf.Min(1f, field.Width * 0.5f / radius));

            shapes.Disc(x, y, radius, DialInk.Disc);
            DrawFace(frame);
            // The rim glows while the tempo is up.
            shapes.Ring(x, y, radius, 2f + 2f * frame.Stage.Rush, frame.Stage.Rush > 0.5f ? DialInk.Then : DialInk.Tick);
            DrawMarks(frame, half * 1.3f);
        }

        /// <summary>The score in the middle of the dial, the best one under it, and what each thumb does.</summary>
        private void DrawFace(in DialFrame frame)
        {
            var (painter, field, words) = (frame.Painter, frame.Field, frame.Words);
            var score = frame.Stage.Session.Score;
            var unit = frame.Unit;
            var (down, cap, under, side) = field.Low ? (45f, 26f, 17f, 14f) : field.Tall ? (122f, 72f, 34f, 58f) : (56f, 40f, 24f, 24f);
            var digits = field.Rim + down;
            Dial.Digits(painter, wide, frame.Stage.Digits, frame.Middle, digits, cap, field.Width - 30f, DialInk.Light);
            if (frame.Flow.Step != FlowStep.Title)
            {
                // The best score follows the score from the moment it is beaten.
                Body(frame, words.Best + "  " + score.Best, frame.Middle, digits + cap / 2f + under * unit, (field.Tall ? 16f : 14f) * unit,
                    score.IsRecord ? DialInk.Now : DialInk.Light.Fade(0.7f));
            }
            if (!frame.Stage.Touch) return;
            var y = field.Height - side;
            Body(frame, words.JumpSide, field.Width * 0.16f, y, 19f * unit, DialInk.Light.Fade(0.7f));
            Body(frame, words.SlideSide, field.Width * 0.84f, y, 19f * unit, DialInk.Light.Fade(0.7f));
        }

        /// <summary>A mark every two metres, and a number every ten.</summary>
        private void DrawMarks(in DialFrame frame, float reach)
        {
            var (shapes, field) = (frame.Shapes, frame.Field);
            var distance = frame.Runner.Distance;
            var steps = (int)(reach * 2f * field.Radius / field.Zoom / MarkEvery) + 1;
            var first = Mathf.FloorToInt(distance / MarkEvery) - steps / 2;
            for (var i = first; i < first + steps; i++)
            {
                var ahead = i * MarkEvery - distance;
                var labelled = i % MarksToLabel == 0;
                Dial.TickMark(shapes, frame.Middle, frame.Center, Dial.Up + field.TurnAt(ahead), field.Radius - (labelled ? 14f : 8f), field.Radius - 2f, 1.5f, DialInk.Tick);
                if (!labelled || i <= 0) continue;
                field.Place(ahead, 0f, out var x, out var y, out var turn);
                shapes.Push(x, y, turn);
                frame.Painter.Text(narrow, (i * 2).ToString(), 0f, 15f + 13f * frame.Unit, 13f * frame.Unit, DialInk.Tick);
                shapes.Pop();
            }
        }

        private static void DrawThing(in DialFrame frame, Thing thing)
        {
            if (thing.Taken || !frame.Shows(thing.X, 160f)) return;
            var shapes = frame.Shapes;
            frame.PushOnTrack(thing.X, thing.Kind == Kind.Leaf ? thing.Y : thing.Bottom);
            switch (thing.Kind)
            {
                case Kind.Leaf:
                    DrawLeaf(shapes, Mathf.Sin(frame.Spin * 2.2f + thing.X * 0.013f) * 0.16f);
                    break;
                case Kind.Snail:
                    DrawSnail(shapes, thing.HalfWidth, Mathf.Sin(frame.Spin * 3f + thing.X) * 2f);
                    break;
                case Kind.Plant:
                    DrawPlant(shapes, thing.HalfWidth, thing.HalfHeight * 2f, 0.5f + Mathf.Sin(frame.Spin * 4f + thing.X) * 0.16f);
                    break;
                case Kind.Plank:
                    DrawPlank(shapes, thing.HalfWidth, thing.HalfHeight * 2f);
                    break;
            }
            shapes.Pop();
        }

        /// <summary>Two arcs and a rib.</summary>
        private static void DrawLeaf(Shapes shapes, float sway)
        {
            shapes.Push(0f, 0f, -0.6f + sway);
            shapes.Poly(DialInk.Light, -17f, 0f, -9f, -7.5f, 1f, -10f, 10f, -7f, 17f, 0f, 10f, 7f, 1f, 10f, -9f, 7.5f);
            shapes.Line(-22f, 0f, -16f, 0f, 2f, DialInk.Light);
            shapes.Line(-13f, 0f, 11f, 0f, 1.6f, DialInk.Tick);
            shapes.Pop();
        }

        /// <summary>A shell with a spiral, as wide as the circle that hurts, and two stalks that look at him.</summary>
        private static void DrawSnail(Shapes shapes, float radius, float nod)
        {
            shapes.Pill(-radius + 7f, -5f, radius - 6f, -5f, 10f, DialInk.Then);
            shapes.Line(-radius + 11f, -8f, -radius + 3f, -31f - nod, 3.4f, DialInk.Then);
            shapes.Line(-radius + 18f, -8f, -radius + 15f, -36f + nod, 3.4f, DialInk.Then);
            shapes.Disc(-radius + 3f, -31f - nod, 3.8f, DialInk.Then);
            shapes.Disc(-radius + 15f, -36f + nod, 3.8f, DialInk.Then);
            shapes.Disc(4f, -radius, radius - 4f, DialInk.Then);
            shapes.Arc(4f, -radius, radius - 13f, 0.5f, 5.3f, 4f, DialInk.ThenDark);
            shapes.Arc(7f, -radius, radius - 23f, 2.1f, 6.9f, 4f, DialInk.ThenDark);
        }

        /// <summary>A round head on a bent stem. Its mouth is a wedge cut out of the head, and it opens towards him.</summary>
        private static void DrawPlant(Shapes shapes, float half, float height, float bite)
        {
            var head = -height + half;
            shapes.Line(0f, 0f, 8f, -height * 0.28f, 8f, DialInk.Then);
            shapes.Line(8f, -height * 0.28f, 0f, head, 8f, DialInk.Then);
            shapes.Poly(DialInk.Then, 0f, -4f, -half, -24f, -half * 0.45f, 0f);
            shapes.Poly(DialInk.Then, 0f, -4f, half, -24f, half * 0.45f, 0f);
            shapes.Disc(0f, head, half, DialInk.Then);
            shapes.Pie(0f, head, half + 1.5f, Mathf.PI - bite, Mathf.PI + bite, DialInk.Night);
            shapes.Disc(7f, head - half * 0.5f, 4.5f, DialInk.ThenDark);
            shapes.Arc(0f, head, half - 8f, -0.9f, 0.9f, 3.5f, DialInk.ThenDark);
        }

        /// <summary>Three boards on two ropes, with two screws in each board.</summary>
        private static void DrawPlank(Shapes shapes, float half, float height)
        {
            const float between = 5f, rope = 600f;
            var board = (height - 2f * between) / 3f;
            for (var side = -1; side <= 1; side += 2) shapes.Line(side * half * 0.62f, -height + 2f, side * half * 0.62f, -height - rope, 3f, DialInk.ThenDark);
            for (var i = 0; i < 3; i++)
            {
                float top = -height + i * (board + between), middle = top + board / 2f;
                shapes.Poly(DialInk.Then, -half, top, half, top, half, top + board, -half, top + board);
                shapes.Line(-half + 26f, middle, half - 26f, middle, 2f, DialInk.ThenDark);
                shapes.Disc(-half + 13f, middle, 4.5f, DialInk.ThenDark);
                shapes.Disc(half - 13f, middle, 4.5f, DialInk.ThenDark);
            }
        }

        /// <summary>The three colours of the hero. After a hit they are faint for as long as nothing can hurt him.</summary>
        private readonly struct HeroInk
        {
            public readonly Ink Body, Mark, Eye;

            public HeroInk(float share)
            {
                Body = DialInk.Now.Fade(share);
                Mark = DialInk.OnNow.Fade(share);
                Eye = DialInk.Light.Fade(share);
            }
        }

        private static void DrawRunner(in DialFrame frame)
        {
            var (runner, shapes, stage) = (frame.Runner, frame.Shapes, frame.Stage);
            var safe = frame.Run.Safe > 0f && !frame.Run.Over;
            var ink = new HeroInk(safe && (stage.Calm || Mathf.Repeat(stage.Clock, 0.16f) < 0.08f) ? 0.45f : 1f);
            var stride = runner.Distance / 26f;
            var thread = runner.Distance * 0.12f;
            switch (runner.Pose)
            {
                case Pose.Run:
                    frame.PushOnTrack(runner.Distance, Mathf.Abs(Mathf.Sin(stride)) * 4f, 0.1f);
                    shapes.Push(0f, -Hip);
                    DrawLegs(shapes, ink, Mathf.Sin(stride) * 20f, Hip - Mathf.Max(0f, Mathf.Cos(stride)) * 12f, -Mathf.Sin(stride) * 20f, Hip - Mathf.Max(0f, -Mathf.Cos(stride)) * 12f);
                    DrawBody(shapes, ink, 22f + Mathf.Sin(stride) * 9f, -38f - Mathf.Cos(stride) * 6f, -22f - Mathf.Sin(stride) * 9f, -38f + Mathf.Cos(stride) * 6f, thread, down: false);
                    shapes.Pop();
                    break;
                case Pose.Jump:
                    frame.PushOnTrack(runner.Distance, runner.Y, 0.04f);
                    shapes.Push(0f, -Hip);
                    DrawStretched(shapes, ink, thread);
                    shapes.Pop();
                    break;
                case Pose.DoubleJump:
                    // He turns over once in the first half second, then stretches out.
                    var roll = stage.Calm ? 1f : Curve.Smooth(runner.PoseAge / 0.5f);
                    frame.PushOnTrack(runner.Distance, runner.Y);
                    shapes.Push(0f, -HalfHeight, roll * Dial.Turn);
                    shapes.Push(0f, HalfHeight - Hip);
                    if (roll < 1f)
                    {
                        DrawLegs(shapes, ink, 16f, 18f, 20f, 9f);
                        DrawBody(shapes, ink, 20f, -34f, -6f, -30f, thread, down: false);
                    }
                    else DrawStretched(shapes, ink, thread);
                    shapes.Pop();
                    shapes.Pop();
                    break;
                case Pose.Low:
                    DrawLow(frame, ink, thread);
                    return;
                case Pose.Down:
                    DrawDown(frame, ink, thread);
                    return;
            }
            shapes.Pop();
        }

        private static void DrawStretched(Shapes shapes, in HeroInk ink, float thread)
        {
            DrawLegs(shapes, ink, -5f, Hip, -16f, Hip - 5f);
            DrawBody(shapes, ink, 25f, -80f, -23f, -76f, thread, down: false);
        }

        /// <summary>He lies back and slides on his heels, under the planks.</summary>
        private static void DrawLow(in DialFrame frame, in HeroInk ink, float thread)
        {
            const float hipX = 30f, hipUp = 15f;
            var shapes = frame.Shapes;
            frame.PushOnTrack(frame.Runner.Distance, 0f);
            if (!frame.Stage.Calm)
                for (var i = 0; i < 3; i++)
                {
                    var age = Mathf.Repeat(frame.Stage.Clock * 3f + i / 3f, 1f);
                    shapes.Line(60f - age * 150f, -3f, 44f - age * 150f, -3f, 3f * (1f - age), DialInk.Tick);
                }
            shapes.Push(hipX, -hipUp);
            DrawLegs(shapes, ink, 46f, hipUp - 7f, 42f, hipUp - 16f);
            shapes.Push(0f, 0f, -1.2f);
            DrawBody(shapes, ink, 30f, -50f, -8f, -24f, thread, down: false);
            shapes.Pop();
            shapes.Pop();
            shapes.Pop();
        }

        /// <summary>He drops from where he was hit and tumbles onto his back.</summary>
        private static void DrawDown(in DialFrame frame, in HeroInk ink, float thread)
        {
            const float lying = 30f;
            var shapes = frame.Shapes;
            var share = frame.Stage.Calm ? 1f : Curve.Out(frame.Flow.Age / TumbleFor);
            frame.PushOnTrack(frame.Runner.Distance, frame.Runner.Y * (1f - share));
            shapes.Push(-10f * share, -Mathf.Lerp(Hip, lying, share), Mathf.Lerp(0.1f, -Mathf.PI / 2f, share));
            DrawLegs(shapes, ink, 5f, Hip, -6f, Hip - 3f);
            DrawBody(shapes, ink, 26f, -44f, -26f, -46f, thread, down: true);
            shapes.Pop();
            shapes.Pop();
        }

        /// <summary>A boot on one leg and a peg for the other. The feet are given from his hips.</summary>
        private static void DrawLegs(Shapes shapes, in HeroInk ink, float bootX, float bootY, float pegX, float pegY)
        {
            shapes.Pill(-4f, 0f, (pegX - 4f) * 0.4f, pegY * 0.4f, 6f, ink.Body);
            shapes.Line((pegX - 4f) * 0.4f, pegY * 0.4f, pegX, pegY - 2f, 3.4f, ink.Body);
            shapes.Disc(pegX, pegY - 2.5f, 3.2f, ink.Body);
            shapes.Pill(4f, 0f, bootX, bootY - 4f, 6f, ink.Body);
            shapes.Pill(bootX - 1f, bootY - 4f, bootX + 9f, bootY - 4f, 8f, ink.Body);
        }

        /// <summary>
        /// The pirate screw from his hips up: a threaded shank, a wide six-sided head, a tricorn with a skull, a patch
        /// over one eye, and a hook for one hand.
        /// </summary>
        private static void DrawBody(Shapes shapes, in HeroInk ink, float hookX, float hookY, float handX, float handY, float thread, bool down)
        {
            const float neck = -66f, crown = -96f, pitch = 9f;
            shapes.Line(-9f, neck + 8f, handX, handY, 5f, ink.Body);
            shapes.Disc(handX, handY, 4.4f, ink.Body);

            shapes.Poly(ink.Body, -13f, neck, 13f, neck, 9f, -8f, 0f, 3f, -9f, -8f);
            for (var y = neck + 5f + Mathf.Repeat(thread, pitch); y < -8f; y += pitch)
            {
                // The shank narrows towards its tip.
                var half = 12.4f + (y - neck) * -0.07f;
                shapes.Line(-half, y + 2.4f, half, y - 2.4f, 2.2f, ink.Mark);
            }

            shapes.Poly(ink.Body, -31f, neck - 15f, -22f, crown, 22f, crown, 31f, neck - 15f, 22f, neck, -22f, neck);
            shapes.Poly(ink.Body, -30f, crown + 1f, 30f, crown + 1f, 36f, crown - 7f, -36f, crown - 7f);
            shapes.Poly(ink.Body, -36f, crown - 7f, -30f, crown + 1f, -47f, crown - 13f);
            shapes.Poly(ink.Body, 36f, crown - 7f, 30f, crown + 1f, 47f, crown - 13f);
            shapes.Poly(ink.Body, -21f, crown - 7f, -15f, crown - 26f, 15f, crown - 26f, 21f, crown - 7f);
            shapes.Line(-29f, crown, 29f, crown, 2.4f, ink.Mark);
            shapes.Disc(0f, crown - 16f, 5f, ink.Eye);
            shapes.Line(-5.5f, crown - 9.5f, 5.5f, crown - 9.5f, 1.8f, ink.Eye);
            shapes.Disc(-1.9f, crown - 16.6f, 1.25f, ink.Mark);
            shapes.Disc(1.9f, crown - 16.6f, 1.25f, ink.Mark);

            // The strap runs through the patch, from the back of his head to his brow.
            shapes.Line(-29f, neck - 24.6f, 28f, neck - 8.8f, 2f, ink.Mark);
            shapes.Disc(2f, neck - 16f, 6.5f, ink.Mark);
            if (down)
            {
                shapes.Line(14f, neck - 19f, 22f, neck - 11f, 2.2f, ink.Mark);
                shapes.Line(14f, neck - 11f, 22f, neck - 19f, 2.2f, ink.Mark);
            }
            else
            {
                shapes.Disc(18f, neck - 15f, 5.6f, ink.Eye);
                shapes.Disc(19.6f, neck - 15f, 2.7f, ink.Mark);
            }
            shapes.Line(11f, neck - 5.5f, 21f, neck - 6.5f, 1.8f, ink.Mark);

            shapes.Line(9f, neck + 8f, hookX, hookY, 5f, ink.Body);
            shapes.Arc(hookX + 6f, hookY, 6f, -0.7f, Mathf.PI, 3f, ink.Body);
        }

        private static void DrawEffect(in DialFrame frame, in Moment<Happening> effect)
        {
            var (at, age, shapes) = (effect.What, effect.Age, frame.Shapes);
            frame.PushOnTrack(at.X, at.Y);
            switch (at.What)
            {
                case What.LeafTaken:
                    if (age < 0.35f) shapes.Ring(0f, 0f, 14f + 20f * Curve.Out(age / 0.35f), 5f * (1f - age / 0.35f), DialInk.Now);
                    break;
                case What.JumpedAgain:
                    if (age < 0.3f) shapes.Ring(0f, 0f, 12f + 26f * Curve.Out(age / 0.3f), 4f * (1f - age / 0.3f), DialInk.Now);
                    break;
                case What.Landed:
                    DrawDust(shapes, age);
                    break;
                case What.Hurt:
                    Dial.Hit(shapes, 0f, -HalfHeight, age);
                    break;
                case What.Died:
                    Dial.Burst(shapes, 0f, -HalfHeight, age, 1.1f, DialInk.Then);
                    if (!frame.Stage.Calm) Dial.Shards(shapes, 0f, -HalfHeight, age, effect.Number, 26f, 1.2f, DialInk.Now);
                    break;
            }
            shapes.Pop();
        }

        /// <summary>
        /// The points of the last leaf he took, over his head. Leaves lie a sixth of a second apart, so a number at
        /// each leaf would lie on the next one.
        /// </summary>
        private void DrawPoints(in DialFrame frame)
        {
            var (points, age) = (0, float.MaxValue);
            foreach (var effect in frame.Stage.Effects)
                if (effect.What.What == What.LeafTaken && effect.Age < age) (points, age) = (effect.What.Points, effect.Age);
            if (age > 0.6f) return;
            frame.PushOnTrack(frame.Runner.Distance, frame.Runner.Top);
            frame.Painter.Text(narrow, "+" + points, 0f, -26f - 16f * Curve.Out(age / 0.6f), 26f, DialInk.Now.Fade(1f - Curve.Seg(age, 0.4f, 0.6f)));
            frame.Shapes.Pop();
        }

        private static void DrawDust(Shapes shapes, float age)
        {
            if (age > 0.3f) return;
            var share = age / 0.3f;
            for (var side = -1; side <= 1; side += 2)
                shapes.Disc(side * (16f + 34f * Curve.Out(share)), -5f, 7f * (1f - share), DialInk.Tick);
        }

        /// <summary>Three hearts at the top left. A lost one stays as a dark mark.</summary>
        private static void DrawHearts(in DialFrame frame)
        {
            if (frame.Flow.Step == FlowStep.Title) return;
            var (shapes, view) = (frame.Shapes, frame.View);
            var unit = frame.Unit;
            for (var i = 0; i < Run.FullHearts; i++)
            {
                var ink = i < frame.Run.Hearts ? DialInk.Now : DialInk.Orbit;
                shapes.Push(view.Left + (30f + i * 30f) * unit, view.Top + 30f * unit, 0f, unit);
                shapes.Disc(-5.2f, -3f, 6f, ink);
                shapes.Disc(5.2f, -3f, 6f, ink);
                shapes.Poly(ink, -10.6f, 0f, 10.6f, 0f, 0f, 12f);
                shapes.Pop();
            }
        }

        private void DrawWords(in DialFrame frame)
        {
            if (frame.Flow.Step == FlowStep.Title) DrawTitle(frame);
            else if (frame.Flow.Step == FlowStep.Lost) DrawEnd(frame);
            else DrawFasterNews(frame);
        }

        private void DrawTitle(in DialFrame frame)
        {
            var (words, y, unit) = (frame.Words, frame.WordsY, frame.Unit);
            var (jump, slide) = frame.Stage.HowTo;
            Fitted(frame, wide, Words.Name, y, frame.Field.Low ? 48f * unit : 76f, DialInk.Light);
            Fitted(frame, sans, words.Made, y + 30f * unit, 16f * unit, DialInk.Then);
            Fitted(frame, sans, words.Remade, y + 51f * unit, 14f * unit, DialInk.Light.Fade(0.7f));
            Headline(frame, words.Start, frame.WordsX, y + 102f * unit, 28f * unit, DialInk.Now);
            var next = Hint(frame, jump, y + 128f * unit);
            Hint(frame, slide, next);
        }

        /// <summary>One line of how to play, or two where the screen is too narrow for it.</summary>
        /// <returns>The baseline of the line under it.</returns>
        private float Hint(in DialFrame frame, string text, float baseline)
        {
            var size = frame.View.AtLeast(15f, 16f);
            var middle = text.Length / 2;
            var cut = frame.Painter.Measure(sans, text, size) > frame.WordsRoom ? text.IndexOf(' ', middle) : -1;
            foreach (var line in cut < 0 ? new[] { text } : new[] { text.Substring(0, cut), text.Substring(cut + 1) })
            {
                Fitted(frame, sans, line, baseline, size, DialInk.Light.Fade(0.85f));
                baseline += size * 1.4f;
            }
            return baseline;
        }

        /// <summary>The word that says the speed is about to double. It beats twice before it does.</summary>
        private void DrawFasterNews(in DialFrame frame)
        {
            foreach (var effect in frame.Stage.Effects)
            {
                if (effect.What.What != What.FasterSoon || effect.Age > FasterNewsFor) continue;
                var beat = frame.Stage.Calm || effect.Age > Tempo.WarnFor ? 1f : 0.45f + 0.55f * Mathf.Abs(Mathf.Cos(effect.Age * Mathf.PI * 2f));
                var fade = beat * (1f - Curve.Seg(effect.Age, FasterNewsFor - 0.3f, FasterNewsFor));
                var size = frame.Words.Chinese ? 34f : 27f;
                var half = frame.Painter.Measure(frame.Words.Chinese ? serif : wide, frame.Words.Faster, size) / 2f;
                Headline(frame, frame.Words.Faster, frame.WordsX - 22f, frame.WordsY, 34f, DialInk.Light.Fade(fade));
                for (var i = 0; i < 3; i++)
                {
                    var x = frame.WordsX - 22f + half + 16f + i * 15f;
                    frame.Shapes.Line(x, frame.WordsY - 23f, x + 10f, frame.WordsY - 12f, 4f, DialInk.Then.Fade(fade));
                    frame.Shapes.Line(x + 10f, frame.WordsY - 12f, x, frame.WordsY - 1f, 4f, DialInk.Then.Fade(fade));
                }
            }
        }

        private void DrawEnd(in DialFrame frame)
        {
            var (words, age, x, y, unit) = (frame.Words, frame.Flow.Age, frame.WordsX, frame.WordsY, frame.Unit);
            var score = frame.Stage.Session.Score;
            // The words stand in front of whatever he ran into, so that goes dim.
            var share = Curve.Seg(age, 0.4f, 0.8f);
            Strip(frame, frame.View.Top - 9f, frame.View.Bottom + 9f, 0.7f * share);
            // On a phone it stands right behind them, so they get a darker strip, which fills a low screen.
            if (frame.Field.Low) Strip(frame, frame.View.Top - 9f, frame.View.Bottom + 9f, 0.8f * share);
            if (frame.Field.Tall) Strip(frame, y - 58f * unit, y + 136f * unit, 0.9f * share);
            Title(frame, words.Lost, y, frame.Field.Low ? 44f * unit : 54f, age - 0.4f, DialInk.Light);
            if (age < LevelFlow.EndRest) return;
            Body(frame, words.Score + "  " + score.Now, x, y + 38f * unit, 18f * unit, DialInk.Light.Fade(0.85f));
            var beaten = score.IsRecord && score.Best > 0;
            Body(frame, beaten ? words.Record : words.Best + "  " + score.Best, x, y + 64f * unit, 18f * unit, beaten ? DialInk.Now : DialInk.Light.Fade(0.85f));
            Headline(frame, words.TryAgain, x, y + 118f * unit, 28f * unit, DialInk.Now);
        }

        /// <summary>Night from side to side.</summary>
        private static void Strip(in DialFrame frame, float top, float bottom, float strength)
        {
            float left = frame.View.Left - 9f, right = frame.View.Right + 9f;
            frame.Shapes.Poly(DialInk.Night.Fade(strength), left, top, right, top, right, bottom, left, bottom);
        }

        /// <summary>A headline that rises into place.</summary>
        private void Title(in DialFrame frame, string text, float baseline, float size, float age, Ink ink)
        {
            if (age <= 0f) return;
            var share = frame.Stage.Calm ? 1f : Curve.Out(age / 0.6f);
            Headline(frame, text, frame.WordsX, baseline + (1f - share) * 26f, size, ink.Fade(share));
        }

        private void Headline(in DialFrame frame, string text, float x, float baseline, float size, Ink ink) =>
            frame.Painter.Text(frame.Words.Chinese ? serif : wide, text, x, baseline, frame.Words.Chinese ? size : size * 0.8f, ink);

        private void Body(in DialFrame frame, string text, float x, float baseline, float size, Ink ink) =>
            frame.Painter.Text(sans, text, x, baseline, size, ink);

        /// <summary>A line in the middle, made smaller when the screen is too narrow for it.</summary>
        private static void Fitted(in DialFrame frame, Font font, string text, float baseline, float largest, Ink ink)
        {
            var size = largest * Mathf.Min(1f, frame.WordsRoom / frame.Painter.Measure(font, text, largest));
            frame.Painter.Text(font, text, frame.WordsX, baseline, size, ink);
        }

        private static void DrawIris(in DialFrame frame)
        {
            if (frame.Stage.Calm || frame.Flow.Step == FlowStep.Lost) return;
            frame.Field.Place(0f, HalfHeight, out var x, out var y, out _);
            Dial.Iris(frame.Painter, x, y, frame.Flow.Age / Dial.IrisFor);
        }

        /// <summary>The buttons in the corner, and the pause screen over everything.</summary>
        private void DrawPanel(in DialFrame frame)
        {
            var (session, words) = (frame.Stage.Session, frame.Words);
            var panel = new PausePanel(frame.Painter, words.Chinese ? serif : wide, sans, words.Chinese);
            if (session.Pause.IsOn) panel.Screen(PauseScreen.Lay(session.Pause, words.Pause, frame.View), frame.Stage.PauseDown);
            else if (session.CanPause) panel.PauseButton();
            panel.SoundButton(frame.Stage.Muted);
        }
    }
}
