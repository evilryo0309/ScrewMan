namespace ScrewMan
{
    public enum What
    {
        Jumped,
        JumpedAgain,
        Landed,
        Slid,
        LeafTaken,
        Hurt,
        Died,
        FasterSoon,
        Faster,
        Slower,
        RunBegan,
        RunOver,
    }

    /// <summary>One thing that happened in the run, for the sounds and the effects to answer.</summary>
    public readonly struct Happening
    {
        public readonly What What;
        /// <summary>Where it happened: the distance along the track and the height above the ground.</summary>
        public readonly float X, Y;
        public readonly int Points;

        public Happening(What what, float x = 0f, float y = 0f, int points = 0)
        {
            What = what;
            X = x;
            Y = y;
            Points = points;
        }
    }
}
