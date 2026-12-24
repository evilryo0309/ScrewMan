using System;
using System.IO;
using System.Linq;
using Kit;
using NUnit.Framework;
using ScrewMan;
using UnityEditor;
using UnityEngine;

/// <summary>Draws every screen, every obstacle and every pose with each look into Logs/looks, so a new look can be seen without a build.</summary>
public class LookTests
{
    private const float Frame = 1f / 60f;

    /// <summary>Screen pixels, and how many of them are one pixel of the page: a computer, a phone, and the same phone held sideways.</summary>
    private static readonly (string Name, int Width, int Height, float Ratio)[] Screens = { ("wide", 1920, 1080, 1f), ("tall", 780, 1688, 2f), ("low", 1688, 692, 2f) };

    private static readonly string[] Looks = AssetDatabase.FindAssets("t:Look").Select(AssetDatabase.GUIDToAssetPath).ToArray();

    [Test]
    public void ALookDrawsEveryScreen([ValueSource(nameof(Looks))] string path, [Values("wide", "tall", "low")] string shape, [Values] bool chinese)
    {
        var look = AssetDatabase.LoadAssetAtPath<Look>(path);
        var (_, width, height, ratio) = Screens.Single(s => s.Name == shape);
        var phone = shape != "wide";
        var session = new Session(seed: 11, best: 0);
        var stage = new Stage(session, chinese ? Words.Zh : Words.En, calm: false) { Field = Field.Fit(width / ratio, height / ratio), Touch = phone };
        var painter = new Painter(Shader.Find("Kit/Paint"));
        var target = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        var name = $"{look.name}-{shape}-{(chinese ? "zh" : "en")}";
        try
        {
            Color32[] Shoot(string moment) => Snap(painter, look, stage, target, ratio, $"{name}-{moment}");
            void Play(float seconds, Func<Run, Controls> pilot)
            {
                for (var left = seconds; left > 0f; left -= Frame) stage.Advance(Frame, pilot(session.Run), press: false);
            }
            void PlayUntil(Func<bool> done, Func<Run, Controls> pilot)
            {
                for (var frame = 0; frame < 9000 && !done(); frame++) stage.Advance(Frame, pilot(session.Run), press: false);
                Assert.That(done(), Is.True);
            }
            bool Near(Kind kind, float within = 12f) => session.Run.Track.Things.Any(t => t.Kind == kind && Mathf.Abs(t.X - session.Run.Runner.Distance) < within);
            bool Told(What what) => session.Happenings.Any(h => h.What == what);

            Play(1f, _ => default);
            AssertNoWordsAtTheSides(Shoot("title"), width, height);
            stage.Advance(Frame, default, press: true);
            Play(0.25f, _ => default);
            Shoot("opening");
            PlayUntil(() => session.Run.Leaves == 3, CarefulPilot.Play);
            Shoot("leaves");
            session.Halt();
            Shoot("paused");
            stage.Advance(Frame, default, press: false, PauseChoice.GoOn);
            foreach (var kind in new[] { Kind.Snail, Kind.Plant, Kind.Plank })
            {
                PlayUntil(() => Near(kind), CarefulPilot.Play);
                Shoot(kind.ToString().ToLowerInvariant());
            }
            PlayUntil(() => Told(What.FasterSoon), CarefulPilot.Play);
            Play(0.5f, CarefulPilot.Play);
            Shoot("faster-soon");
            PlayUntil(() => session.Tempo.Scale == Tempo.Fast, CarefulPilot.Play);
            PlayUntil(() => session.Run.Runner.Pose == ScrewMan.Pose.DoubleJump, CarefulPilot.Play);
            Play(0.2f, CarefulPilot.Play);
            Shoot("somersault");
            Assert.That(session.Run.Hearts, Is.EqualTo(Run.FullHearts), "the careful pilot was hurt");
            PlayUntil(() => Told(What.Hurt), _ => default);
            Play(0.1f, _ => default);
            Shoot("hurt");
            // The planks are the obstacles that hang where the words come.
            PlayUntil(() => session.Flow.Step == FlowStep.Lost, WalkIntoPlanks);
            Assert.That(Near(Kind.Plank, within: 100f), Is.True, "he fell far from a plank");
            Play(0.15f, _ => default);
            Shoot("tumble");
            Play(1.5f, _ => default);
            var lost = Shoot("lost");
            AssertNoWordsAtTheSides(lost, width, height);
            if (phone) AssertOnlyNightBehindTheAmberWords(lost, width, height);
        }
        finally
        {
            painter.Dispose();
            target.Release();
        }
    }

    private static void AssertNoWordsAtTheSides(Color32[] picture, int width, int height)
    {
        var margin = width / 50;
        // Rows count from the bottom of the picture, and the sky is its upper half.
        for (var y = height / 2; y < height; y++)
            for (var x = 0; x < margin; x++)
                foreach (var pixel in new[] { picture[y * width + x], picture[y * width + width - 1 - x] })
                    Assert.That(pixel.r, Is.LessThan(200), $"a word touches the side, {height - y} from the top");
    }

    private static Controls WalkIntoPlanks(Run run)
    {
        var next = run.Track.Things.Where(t => t.Kind != Kind.Leaf && t.Right > run.Runner.Distance - Runner.Width).OrderBy(t => t.Left).First();
        return next.Kind == Kind.Plank ? default : CarefulPilot.Play(run);
    }

    /// <summary>The line to play again is amber. Anything purple in its rows is an obstacle that shows through.</summary>
    private static void AssertOnlyNightBehindTheAmberWords(Color32[] picture, int width, int height)
    {
        var rows = Enumerable.Range(height / 2, height / 2).Select(y => picture.Skip(y * width).Take(width).ToArray()).Where(row => row.Any(p => p.r > 200 && p.b < 100)).ToArray();
        Assert.That(rows, Is.Not.Empty, "no amber words");
        foreach (var row in rows) Assert.That(row.Max(p => p.b > p.r ? p.b : 0), Is.LessThan(50), "something shows through behind the words");
    }

    private static Color32[] Snap(Painter painter, Look look, Stage stage, RenderTexture target, float ratio, string name)
    {
        RenderTexture.active = target;
        GL.Clear(true, true, Color.black);
        painter.Paint(View.Fit(target.width, target.height, stage.Field.Width, stage.Field.Height, ratio), () => look.Draw(painter, stage));
        var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        RenderTexture.active = null;
        Directory.CreateDirectory("Logs/looks");
        File.WriteAllBytes($"Logs/looks/{name}.png", picture.EncodeToPNG());

        var pixels = picture.GetPixels32();
        var colors = pixels.Distinct().Take(20).Count();
        UnityEngine.Object.DestroyImmediate(picture);
        Assert.That(colors, Is.EqualTo(20), $"{name} is close to empty");
        Assert.That(painter.Shapes.Vertices.Any(v => float.IsNaN(v.X) || float.IsNaN(v.Y)), Is.False, name);
        return pixels;
    }
}
