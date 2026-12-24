using Kit;

namespace ScrewMan
{
    /// <summary>Every text on screen. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public string Made, Remade, Start;
        public string JumpByTouch, SlideByTouch, JumpByKeys, SlideByKeys;
        public string JumpSide, SlideSide, Faster;
        public string Lost, Score, Best, Record, TryAgain;
        public PauseWords Pause;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public const string Name = "SCREWMAN";

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Made = "2015 年的跑酷遊戲，2026 年重做",
            Remade = "規則照原作，畫面全部重畫",
            Start = "按一下開始",
            JumpByTouch = "點左邊跳，在空中再點一次是二段跳",
            SlideByTouch = "按住右邊滑壘，從木板底下過去",
            JumpByKeys = "空白鍵或滑鼠左鍵跳，在空中再按一次是二段跳",
            SlideByKeys = "按住 ↓ 或滑鼠右鍵滑壘，從木板底下過去",
            JumpSide = "跳",
            SlideSide = "滑壘",
            Faster = "加速",
            Lost = "遊戲結束",
            Score = "分數",
            Best = "最高分",
            Record = "新紀錄",
            TryAgain = "再次挑戰吧",
            // The words of the kit speak of a level, and this game has one endless run.
            Pause = new PauseWords { Chinese = true, Paused = "暫停", GoOn = "繼續", StartAgain = "重新開始", Title = "回到標題" },
        };

        public static readonly Words En = new Words
        {
            Made = "A runner from 2015, remade in 2026",
            Remade = "The rules of the original. All art redrawn.",
            Start = "Press to start",
            JumpByTouch = "Tap the left side to jump, and again in the air.",
            SlideByTouch = "Hold the right side to slide under planks.",
            JumpByKeys = "Space or left click to jump, and again in the air.",
            SlideByKeys = "Hold ↓ or right click to slide under planks.",
            JumpSide = "JUMP",
            SlideSide = "SLIDE",
            Faster = "FASTER",
            Lost = "GAME OVER",
            Score = "Score",
            Best = "Highest score",
            Record = "New highest score",
            TryAgain = "Play again",
            Pause = PauseWords.En,
        };
    }
}
