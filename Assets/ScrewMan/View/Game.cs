using System;
using Kit;
using UnityEngine;

namespace ScrewMan
{
    /// <summary>Connects the page, the fingers and the speaker to the rules, and the rules to a look.</summary>
    [RequireComponent(typeof(Camera), typeof(AudioListener))]
    public sealed class Game : MonoBehaviour
    {
        private const string BestKey = "best", MutedKey = "muted";
        private const float MusicVolume = 0.4f;

        [SerializeField] private Look look;
        [SerializeField] private Shader paint;

        private Stage stage;
        private Painter painter;
        private Speaker speaker;
        private Vector2Int screen;
        /// <summary>The finger that pressed the sound button. It does not play until it lifts.</summary>
        private int? onButton;
        private bool probed, jumpHeld;

        private View View => View.Fit(screen.x, screen.y, stage.Field.Width, stage.Field.Height);

        private void Awake()
        {
            var words = WebPage.Query("lang") == "en" ? Words.En : Words.Zh;
            var session = new Session((uint)DateTime.Now.Ticks, PlayerPrefs.GetInt(BestKey));
            stage = new Stage(session, words, WebPage.ReducedMotion) { Touch = WebPage.FingerFirst, Muted = PlayerPrefs.GetInt(MutedKey) == 1 };
            FollowScreen();
            painter = new Painter(paint);
            speaker = new Speaker(gameObject) { Muted = stage.Muted };
            foreach (What what in Enum.GetValues(typeof(What))) speaker.Prepare(Sounds.For(what));
            speaker.Prepare(Sounds.Music, loop: true);
            probed = WebPage.Query("probe") != null;
            WebPage.SleepWhenHidden();
        }

        private void OnDestroy() => painter.Dispose();

        private void Update()
        {
            FollowScreen();
            var controls = ReadControls(out var press);
            stage.Advance(Time.unscaledDeltaTime, controls, press);
            if (press) speaker.PlayMusic(Sounds.Music, MusicVolume);
            foreach (var happening in stage.Session.Happenings)
            {
                speaker.Play(Sounds.For(happening.What));
                if (happening.What == What.RunOver) SaveBest();
            }
            if (probed) WebPage.ShareState(Probe.Describe(stage));
        }

        private void OnPostRender() => painter.Paint(View, () => look.Draw(painter, stage));

        private void FollowScreen()
        {
            var now = new Vector2Int(Screen.width, Screen.height);
            if (now == screen) return;
            screen = now;
            stage.Field = Field.Fit(now.x, now.y);
        }

        private Controls ReadControls(out bool press)
        {
            if (Input.GetKeyDown(KeyCode.M)) ToggleSound();
            var tapped = Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W);
            press = tapped || Input.GetKeyDown(KeyCode.Return);
            var jump = tapped || Input.GetKey(KeyCode.Space) || Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W);
            var slide = Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S);
            var view = View;
            foreach (var pointer in Pointer.ReadAll())
            {
                view.ToField(pointer.At.x, pointer.At.y, out var x, out var y);
                if (pointer.Began)
                {
                    stage.Touch = pointer.Touch;
                    if (!pointer.Right && MuteButton.Holds(view, x, y))
                    {
                        onButton = pointer.Id;
                        ToggleSound();
                    }
                    else press = true;
                }
                if (pointer.Id == onButton)
                {
                    if (!pointer.Held) onButton = null;
                    continue;
                }
                if (!pointer.Held && !pointer.Began) continue;
                // In 2015 the left mouse button jumped and the right one slid, and on a phone the jump button was at
                // the bottom left and the slide button at the bottom right. The halves of the screen keep those sides.
                if (pointer.Touch ? x >= stage.Field.Width / 2f : pointer.Right) slide = true;
                else
                {
                    jump = true;
                    tapped |= pointer.Began;
                }
            }
            // On a slow screen a second tap can land before a frame has shown the first one lifted.
            if (tapped && jumpHeld) stage.Advance(0f, new Controls(slide: slide), press: false);
            jumpHeld = jump;
            return new Controls(jump, slide);
        }

        private void ToggleSound()
        {
            stage.Muted = speaker.Muted = !speaker.Muted;
            PlayerPrefs.SetInt(MutedKey, stage.Muted ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void SaveBest()
        {
            PlayerPrefs.SetInt(BestKey, stage.Session.Score.Best);
            PlayerPrefs.Save();
        }
    }
}
