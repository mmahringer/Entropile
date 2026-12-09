using System.Collections.Generic;

namespace Entropile.Core.Outgrow
{
    /// <summary>Anything on the Sky that moves: position and velocity in sky units.</summary>
    public abstract class Body
    {
        public int Id;
        public double X, Y, Vx, Vy;
        /// <summary>Held by a finger: physics leaves it where the finger puts it.</summary>
        public bool Held;
        public double Speed => System.Math.Sqrt(Vx * Vx + Vy * Vy);
    }

    /// <summary>A cloud of gas. Hold it to ignite a star; a long hold makes a heavier star.</summary>
    public sealed class Nebula : Body
    {
        public double Radius, Charge, Born, Seed;
        /// <summary>How much gas: clouds that run into each other add up, and a heavier cloud makes a heavier star.</summary>
        public double Mass = 1;
        /// <summary>Metals: 0 for primordial gas, +1 each time a star's death made it. Stars born from Z ≥ 1 get planets.</summary>
        public int Z;
    }

    /// <summary>The life of a star (docs/Outgrow_Ideas_v2.md §3).</summary>
    public enum StarKind { Proto, Main, Giant, WhiteDwarf, Neutron, BlackHole }

    public sealed class Star : Body
    {
        public double Age, Life, Mass = 1, Pulse;
        public StarKind Kind = StarKind.Main;
        /// <summary>Metals of the gas it was born from; seconds in its current phase.</summary>
        public int Z;
        public double PhaseT;
        public bool Remnant => Kind == StarKind.WhiteDwarf || Kind == StarKind.Neutron || Kind == StarKind.BlackHole;
        public double Size(OutgrowParams p) => p.StarSize * Mass * SizeFactor;
        double SizeFactor => Kind switch
        {
            StarKind.Proto => 0.7, StarKind.Giant => 2.4, StarKind.WhiteDwarf => 0.5, StarKind.Neutron => 0.4, StarKind.BlackHole => 0.8, _ => 1,
        };
        public double AgeFraction => Remnant ? 0 : Age / Life;
        public bool Dying(OutgrowParams p) => !Remnant && Age > Life * p.DyingAt;
        /// <summary>Seconds this star has been close to another one (for binary / three-body moments).</summary>
        public double Paired, Crowded, Isolated;
    }

    public sealed class Civ
    {
        public string Name;
        /// <summary>log10 of the people alive now, and the most there ever were.</summary>
        public double Lp, Peak;
        public bool Mind;
    }

    /// <summary>Made from the ash of a supernova. In orbit it brightens its star; with life it holds a civilization.</summary>
    public sealed class World : Body
    {
        public Star Host;
        public Star LastCapture;
        public Civ Life;
        /// <summary>Put in orbit by the player: it is kept while its star lives.</summary>
        public bool Kept;
        /// <summary>Seconds without host, life or keeper; it crumbles at WorldFade.</summary>
        public double Free;
        public double Seed;
    }

    /// <summary>Carries life. Thrown at a world, it seeds a civilization.</summary>
    public sealed class Comet : Body
    {
        /// <summary>Seconds on the sky; on a sky without edges a comet fades out after CometLife.</summary>
        public double Age;
        public readonly List<(double x, double y)> Tail = new List<(double x, double y)>();
    }

    /// <summary>A supernova's shockwave: ignites gas, sets off old stars (the chain), pushes everything.</summary>
    public sealed class Shock
    {
        public double X, Y, R, Max;
        public int Chain;
        public readonly HashSet<Body> Hit = new HashSet<Body>();
    }

    public enum OutgrowEventKind
    {
        Ignite, Nova, StarDied, Merge, Fed, Orbit, Capture, Life, Mind, Buy, Milestone,
        Binary, ThreeBody, Ejected, Slingshot, CometArrives, LastLight, HeatDeath, BigBang, GasMerged, Planets, Giant, WhiteDwarf, BlackHole, Swallowed, Generation, Evaporated
    }

    /// <summary>Something the presentation should show or sound. Value: chain length, Light gained, level, ...</summary>
    public readonly struct OutgrowEvent
    {
        public readonly OutgrowEventKind Kind;
        public readonly double X, Y, Value;
        public readonly string Text;
        public OutgrowEvent(OutgrowEventKind kind, double x, double y, double value = 0, string text = null)
        { Kind = kind; X = x; Y = y; Value = value; Text = text; }
    }

    /// <summary>A law of physics picked at a Big Bang for one universe.</summary>
    public sealed class Law
    {
        public readonly string Id, Name, Text;
        public Law(string id, string name, string text) { Id = id; Name = name; Text = text; }

        public static readonly Law[] All =
        {
            new Law("grav", "Heavy gravity", "Stars pull twice as hard. Systems tangle, slingshots fling."),
            new Law("twin", "Twin suns", "Every ignition makes a binary pair."),
            new Law("dust", "Fertile dust", "Shockwaves seed life on every world they touch."),
            new Law("fast", "Fast light", "Stars age twice as fast: more supernovae, shorter lives."),
            new Law("warm", "Warm vacuum", "Life grows 50 % faster."),
            new Law("wide", "Wide shocks", "Shockwaves reach 60 % further."),
        };

        public static Law Find(string id)
        {
            foreach (var l in All) if (l.Id == id) return l;
            return null;
        }
    }

    /// <summary>What a universe left behind (the Heat Death tally).</summary>
    public sealed class OutgrowResult
    {
        public int Ignited, Novae, BestChain, WorldsMade, Minds, Merges, Ejections;
        public double LogLives;
        public long Constants;
        public string LawId;
        public readonly List<Civ> Civs = new List<Civ>();
    }
}
