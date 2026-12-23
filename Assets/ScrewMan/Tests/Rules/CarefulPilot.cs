using System.Collections.Generic;
using System.Linq;
using ScrewMan;

/// <summary>Plays with the same two controls as a player, and looks only at what stands on the track ahead.</summary>
public static class CarefulPilot
{
    /// <summary>How far before the middle of a single snail he jumps.</summary>
    private const float HopBefore = 115f;
    /// <summary>How far before the middle of anything higher or wider he jumps, and then jumps again.</summary>
    private const float FirstBefore = 190f, SecondBefore = 108f;
    private const float LowBefore = 60f, LowAfter = 4f;
    /// <summary>Things closer together than this are jumped as one.</summary>
    private const float Together = 30f;

    public static Controls Play(Run run)
    {
        var runner = run.Runner;
        float at = runner.Distance, half = Runner.Width / 2f;
        var slide = run.Track.Things.Any(t => t.Kind == Kind.Plank && at > t.Left - half - LowBefore && at < t.Right + half + LowAfter);

        var group = NextOnTheGround(run.Track.Things, at - half);
        if (group.Count == 0) return new Controls(slide: slide);
        var ahead = (group[0].Left + group[group.Count - 1].Right) / 2f - at;
        var single = group.Count == 1 && group[0].Kind == Kind.Snail;
        var jump = single
            ? runner.Pose == Pose.Run && ahead <= HopBefore
            : runner.Pose == Pose.Run && ahead <= FirstBefore || runner.Pose == Pose.Jump && ahead <= SecondBefore;
        return new Controls(jump, slide);
    }

    private static List<Thing> NextOnTheGround(IEnumerable<Thing> things, float behind)
    {
        var group = new List<Thing>();
        foreach (var thing in things.Where(t => t.Kind == Kind.Snail || t.Kind == Kind.Plant).OrderBy(t => t.Left))
        {
            if (group.Count > 0 && thing.Left - group[group.Count - 1].Right > Together)
            {
                if (group[group.Count - 1].Right >= behind) break;
                group.Clear();
            }
            group.Add(thing);
        }
        return group.Count > 0 && group[group.Count - 1].Right >= behind ? group : new List<Thing>();
    }
}
