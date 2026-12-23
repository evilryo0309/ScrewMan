using System;
using System.Collections.Generic;
using Kit;

namespace ScrewMan
{
    public enum Pose { Run, Jump, DoubleJump, Low, Down }

    /// <summary>The screw. He runs on his own, and the player makes him jump, jump again in the air, and stay low.</summary>
    public sealed class Runner
    {
        /// <summary>The 2015 game measured in its own units. One of them is this long on the track.</summary>
        public const float Unit = 270f;

        public const float Speed = 0.896f * Unit;
        public const float Width = 0.149f * Unit, Height = 0.579f * Unit;
        /// <summary>Low enough to pass 8 under the lowest plank.</summary>
        public const float LowHeight = 87f;

        public const float JumpFor = 1f;
        /// <summary>After this much of a jump he is on his way down and takes no second jump.</summary>
        public const float SecondJumpUntil = 0.75f;
        /// <summary>A press he cannot use yet still counts when he can within this time.</summary>
        public const float RememberPress = 0.25f;

        // The jump of 2015 was drawn by hand, not thrown: he shoots up, hangs, and drops. Heights are in its units.
        private static readonly float[] HopTimes = { 0f, 0.05f, 0.1f, 0.15f, 0.2f, 0.25f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.75f, 0.8f, 0.85f, 0.9f, 0.95f, 1f };
        private static readonly float[] HopHeights = { 0f, 0.117f, 0.207f, 0.274f, 0.32f, 0.35f, 0.366f, 0.374f, 0.37f, 0.373f, 0.364f, 0.347f, 0.316f, 0.27f, 0.204f, 0.115f, 0f };
        private static readonly float[] FlipTimes = { 0f, 0.05f, 0.1f, 0.15f, 0.2f, 0.25f, 0.3f, 0.35f, 0.4f, 0.45f, 0.5f, 0.6f, 0.7f, 0.75f, 0.8f, 0.9f, 1f };
        private static readonly float[] FlipHeights = { 0.37f, 0.431f, 0.499f, 0.569f, 0.639f, 0.704f, 0.762f, 0.809f, 0.842f, 0.857f, 0.85f, 0.765f, 0.606f, 0.508f, 0.404f, 0.191f, 0f };

        private float sincePress = float.MaxValue;
        private bool jumpHeld;

        /// <summary>How far he has run. His middle is here.</summary>
        public float Distance { get; private set; }
        /// <summary>Height of his feet above the ground.</summary>
        public float Y { get; private set; }
        public Pose Pose { get; private set; }
        /// <summary>Seconds of the game's clock since the pose began.</summary>
        public float PoseAge { get; private set; }

        public float Top => Y + (Pose == Pose.Low ? LowHeight : Height);
        public bool InAir => Pose == Pose.Jump || Pose == Pose.DoubleJump;

        internal void Step(float dt, in Controls controls, List<Happening> log)
        {
            Distance += Speed * dt;
            PoseAge += dt;
            sincePress = controls.Jump && !jumpHeld ? 0f : sincePress + dt;
            jumpHeld = controls.Jump;

            if (InAir && PoseAge >= JumpFor) Enter(Pose.Run, What.Landed, log);
            if (Pose == Pose.Low && !controls.Slide) Stand();

            var pressed = sincePress <= RememberPress;
            if (Pose == Pose.Run && pressed) Enter(Pose.Jump, What.Jumped, log);
            else if (Pose == Pose.Run && controls.Slide) Enter(Pose.Low, What.Slid, log);
            else if (Pose == Pose.Jump && pressed && PoseAge <= SecondJumpUntil) Enter(Pose.DoubleJump, What.JumpedAgain, log);

            Y = HeightOf(Pose, PoseAge);
        }

        internal void Fall()
        {
            Pose = Pose.Down;
            PoseAge = 0f;
        }

        private void Stand()
        {
            Pose = Pose.Run;
            PoseAge = 0f;
        }

        /// <summary>How high his feet are this long after a jump began.</summary>
        public static float HeightOf(Pose pose, float age)
        {
            if (pose != Pose.Jump && pose != Pose.DoubleJump) return 0f;
            var drawn = pose == Pose.Jump ? Read(HopTimes, HopHeights, age) : Read(FlipTimes, FlipHeights, age);
            // Over the last quarter the old game mixed the jump back into the run, which pulls him down sooner.
            return drawn * Unit * (1f - Curve.Seg(age, SecondJumpUntil, JumpFor));
        }

        private void Enter(Pose pose, What what, List<Happening> log)
        {
            Pose = pose;
            PoseAge = 0f;
            if (pose != Pose.Run) sincePress = float.MaxValue;
            log.Add(new Happening(what, Distance, pose == Pose.Run ? 0f : Y));
        }

        private static float Read(float[] times, float[] heights, float age)
        {
            var next = Array.FindIndex(times, time => time >= age);
            if (next <= 0) return next == 0 ? heights[0] : 0f;
            return Curve.Mix(heights[next - 1], heights[next], Curve.Seg(age, times[next - 1], times[next]));
        }
    }
}
