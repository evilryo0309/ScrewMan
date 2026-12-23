namespace ScrewMan
{
    /// <summary>What the player holds down in one moment.</summary>
    public readonly struct Controls
    {
        public readonly bool Jump, Slide;

        public Controls(bool jump = false, bool slide = false)
        {
            Jump = jump;
            Slide = slide;
        }
    }
}
