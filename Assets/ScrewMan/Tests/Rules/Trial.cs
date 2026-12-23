using System;
using System.Collections.Generic;
using System.Linq;
using ScrewMan;

/// <summary>Runs one run the way the game does, on ground the test lays, and keeps everything that happened.</summary>
public sealed class Trial
{
    public const float Tick = 1f / 120f;

    public static readonly Controls Jump = new Controls(jump: true);
    public static readonly Controls Slide = new Controls(slide: true);

    public readonly Run Run;
    public readonly List<Happening> Log = new List<Happening>();

    /// <summary>How fast the game's clock runs: 1, or 2 while the tempo is up.</summary>
    public float Tempo = 1f;

    public Runner Runner => Run.Runner;

    public Trial(params Thing[] things) : this(new Track(things)) { }

    public Trial(Track track) => Run = new Run(track);

    public Trial Go(float seconds, Func<Run, Controls> pilot)
    {
        for (var left = seconds; left > Tick / 2f; left -= Tick) Run.Step(Tick * Tempo, pilot(Run), Log);
        return this;
    }

    public Trial Go(float seconds, Controls controls = default) => Go(seconds, _ => controls);

    /// <summary>One press of the jump. The seconds that follow count from the moment he leaves the ground.</summary>
    public Trial Press() => Go(Tick, Jump);

    /// <summary>Goes on until this is true, the run is over, or a minute has passed.</summary>
    public Trial GoUntil(Func<Run, bool> done)
    {
        for (var tick = 0; tick < 7200 && !Run.Over && !done(Run); tick++) Go(Tick);
        return this;
    }

    /// <summary>Goes on until the runner's middle is this far before <paramref name="at"/>.</summary>
    public Trial GoUntilNear(float at, float before = 0f) => GoUntil(run => run.Runner.Distance >= at - before);

    public int Count(What what) => Log.Count(h => h.What == what);
}
