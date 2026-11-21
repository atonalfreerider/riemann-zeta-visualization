using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The finite-field shadow of the grh segments (grh2; docs/experiments/grh-script.md): the elliptic curve E: y² = x³ + 1
/// over F_p, where the Riemann Hypothesis is a theorem (Hasse, 1933). Frobenius α = u + vω (ω = −½ + i√3/2) has
/// |α|² = u² − uv + v² = p and a_p = 2u − v = 2 Re α, so #E(F_p) = p + 1 − a_p; for p ≡ 2 mod 3, a_p = 0 and the eigenvalues
/// are ±i√p (GrhData.CurveP/A/U/V). Four pictures in a row along +x from O = GrhCurveOrigin, set up by exp:grh:curve and
/// driven by eased parameters (exp:tw:gc.KEY:TO:SECONDS); everything starts hidden:
///   P1 E8's clock sorting the primes (centred at O; groups "GRH curve clock")
///     gc.clock    0 … 1: a clock of 30 hours (radius 22, hour 30 at the top, clockwise), the spokes of the eight hours prime
///                 to 30 and the primes 7 ≤ p &lt; 500 on them at radius 3.5 + 18√(p/500)
///     gc.sort     0 … 1: the hours 11, 17, 23, 29 (p ≡ 2 mod 3) turn cyan, 1, 7, 13, 19 stay gold; "p + 1 points" (under
///                 hour 17) and "p + 1 − a points" (under hour 13) fade in at the rim
///     gc.counts1  0 … 1: "p: #E(F_p)" beside the primes below 60
///   P2 the hexagonal lattice, the circle of radius √p and Frobenius (centred at O + (80, 0); gc.lattice fades all of it)
///     gc.lattice  0 … 1: the Eisenstein integers u + vω of norm ≤ 130, 2.2 units apart, the real and imaginary axes, and
///                 with them the circle and α ("GRH curve lattice", "… circle")
///     gc.p        the current prime (default 7): the largest prime of the table (5 … 997) at most round(gc.p)
///     gc.pstep    ≥ 0: the current prime is CurveP[round(gc.pstep)] instead (default −1: off)
///     gc.circle   0 … 1 (default 1): the circle of radius √p (gold for p ≡ 1 mod 3, cyan for p ≡ 2 mod 3) with its 12
///                 lattice points as gold rings, the circles of the smaller primes faintly, and α, ᾱ (or i√p, −i√p)
///     gc.drop     0 … 1: a dashed drop from α to the real axis, "Re α = a/2 = …" at its foot and the count under the lattice
///                 ("GRH curve drop")
///     gc.line     0 … 1 (default 0): the critical line, drawn out both ways from the circle's point (R, 0), with "Re s = ½"
///                 and "one turn of the circle = 2π / log p of height" by its first gap ("GRH curve wind")
///     gc.wind     0 … 1: the line wound onto the circle (curvature gc.wind / R); its gold ticks, at arc lengths
///                 R(±arg α + 2πk), land on α and ᾱ; past .8 "every zero lands on α or ᾱ" (on ±i√p for p ≡ 2 mod 3)
///   P3 the counts in their band (a 44 × 36 chart centred at O + (160, 0); "GRH curve counts")
///     gc.counts   0 … 1: the chart of #E(F_p) − (p + 1) = −a_p against p ≤ 1000 with the band ±2√p
///     gc.countsx  the primes p ≤ gc.countsx as dots (default 1000)
///   P4 Frobenius raised to powers (centred at O + (240, 0); "GRH curve powers", "GRH curve ghost")
///     gc.powers   0 … 1: the circle of radius 14 (|α/√p| = 1) and its centre
///     gc.k        0 … 24: the points (α/√p)^k for k ≤ gc.k (the newest fading in) and their chords, with
///                 #E(F_{p^k}) = p^k + 1 − 2 Re α^k for k ≤ 4 at x + 18 (p = 7 when the current prime is ≡ 2 mod 3)
///     gc.ghost    0 … 1: a red twin of modulus 1.07 that spirals out; the labels 1, 2, 3 give way to it, and so does any
///                 row of counts it would cross
///     gc.rows     0 … 1 (default 1): the counts beside the circle
/// Callouts, exp:callgrh:curve/PART (a number after "=", "@" or nothing, since ":" splits actions): clock/hour=H,
/// clock/p=P, lattice/alpha, lattice/conj, lattice/foot, lattice/circle, lattice/origin, wind/tick=K, wind/top,
/// counts/p=P, counts/band=P, powers/k=K, powers/ghost.
/// </summary>
public partial class SacksSpiral
{
    const float GcClockR = 22f, GcSpokeIn = 3.5f, GcHourR = 24.4f, GcSortR = 28.2f, GcL = 2.2f, GcU = 14f;
    const int GcNormMax = 130, GcMaxK = 24;
    static readonly Vector3 GcLatticeAt = new(80f, 0f, 0f), GcCountsAt = new(160f, 0f, 0f), GcPowersAt = new(240f, 0f, 0f);

    // label sizes (font size before LabelBoost)
    const float GcHourSize = 8f, GcSortSize = 12f, GcCountSize = 8f, GcGreekSize = 13f, GcFootSize = 10.5f, GcReadSize = 12f;
    const float GcReSize = 14f, GcTurnSize = 12f, GcLandSize = 12f, GcTitleSize = 12f, GcTickSize = 9f, GcBandSize = 11f;
    const float GcIndexSize = 11f, GcRowSize = 11f, GcGhostSize = 11f;

    // the "p: N" labels beside the primes below 60: their centres relative to the dots, laid out off-line for the tall frame's
    // labels (LabelBoost 1.3) so that none touches a spoke, a dot, an hour number or another label; with LabelBoost 1 the
    // smaller labels keep the same centres, so they stay inside the same boxes
    static readonly int[] GcCountP = { 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59 };
    static readonly Vector2[] GcCountAt =
    {
        new(1.64f, -.95f), new(2.13f, .57f), new(-1.62f, -1.62f), new(-2.42f, -.65f), new(-2.13f, .57f), new(-1.41f, 1.41f),
        new(-2.13f, .57f), new(2.13f, .57f), new(1.41f, 1.41f), new(2.13f, .57f), new(2.42f, -.65f), new(-2.42f, -.65f),
        new(-1.86f, -1.07f), new(-2.13f, .57f),
    };

    static readonly double[] GcXTicks = { 0, 250, 500, 750, 1000 }, GcYTicks = { -60, 0, 60 };

    /// <summary>A pooled label, moved, coloured and faded only when that changes (so a mute or a focus on it holds).</summary>
    class GcLabel
    {
        public readonly TextBox Box;
        public readonly float Em; // world units per em: its font size × LabelBoost ÷ 10
        public float W;           // its width as last measured (GcWidth)
        readonly Color baseColour;
        bool on = true;
        Vector3 at;
        Color written = new(-1f, -1f, -1f, -1f);

        public GcLabel(TextBox box, float em, Color colour, Vector3 pos)
        {
            Box = box;
            Em = em;
            baseColour = colour;
            at = pos;
        }

        /// <summary>New text (TMP returns at once when it is the same) and its width.</summary>
        public void SetText(string text)
        {
            Box.TextField.text = text;
            W = GcWidth(text, Em);
        }

        public void Show(float alpha) => Show(at, baseColour, alpha);

        public void Show(Vector3 pos, float alpha) => Show(pos, baseColour, alpha);

        public void Show(Vector3 pos, Color colour, float alpha)
        {
            bool show = alpha > .01f;
            if (show != on)
            {
                on = show;
                Box.gameObject.SetActive(show);
            }

            if (!show) return;
            if (pos != at)
            {
                at = pos;
                Box.transform.position = pos;
            }

            colour.a *= Mathf.Clamp01(alpha);
            if (colour == written) return;
            written = colour;
            Box.TextField.color = colour;
        }
    }

    /// <summary>A renderer's tint (its alpha fades it), written only when it changes; the renderer is off while invisible.</summary>
    class GcTint
    {
        readonly Renderer r;
        Color last = new(-1f, -1f, -1f, -1f);

        public GcTint(Renderer renderer) => r = renderer;

        public bool Set(float alpha) => Set(new Color(1f, 1f, 1f, alpha));

        public bool Set(Color c)
        {
            bool on = c.a > .002f;
            if (r.enabled != on) r.enabled = on;
            if (on && c != last)
            {
                last = c;
                Factory.SetColor(r, c);
            }

            return on;
        }
    }

    class GcScene
    {
        public Transform Clock, Lattice, Circle, Drop, Wind, Counts, Powers, Ghost;

        // P1
        public LiveMesh Dial, Spokes;
        public GcTint DialTint, SpokeTint, SplitTint, InertTint;
        public GcLabel[] Hours, CountLabels;
        public GcLabel SortSplit, SortInert;
        public ulong DialSig, SpokeSig;

        // P2
        public LiveMesh Axes, Circles, Frob, DropMesh, Line;
        public GcTint DotsTint, AxesTint, CirclesTint, FrobTint, DropTint, LineTint;
        public GcLabel Alpha, Conj, Foot, Readout, ReLabel, TurnLabel, LandLabel;
        public ulong AxesSig, CirclesSig, FrobSig, DropSig, LineSig;
        public int TextFor = -1;

        // P3
        public GrhChart Chart;
        public LiveMesh Frame, Dots;
        public GcTint FrameTint, ChartDotsTint;
        public readonly List<GcLabel> ChartLabels = new();
        public ulong FrameSig, ChartDotsSig;

        // P4
        public LiveMesh Unit, Walk, GhostMesh;
        public GcTint UnitTint, WalkTint, GhostTint;
        public readonly GcLabel[] Index = new GcLabel[3], Rows = new GcLabel[4];
        public GcLabel GhostLabel;
        public ulong UnitSig, WalkSig, GhostSig, ClashSig;
        public int RowsFor = -1;
        public readonly bool[] RowClash = new bool[4]; // rows that a full ghost would cross: they give way as it comes in

        // the state as drawn now, for callouts
        public int PIndex = 1;
        public float WindF, K, GhostF;

        public bool Alive => Clock != null && Lattice != null && Circle != null && Drop != null && Wind != null && Counts != null &&
                             Powers != null && Ghost != null;
    }

    GcScene gcScene;

    // ---- set-up ---------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:curve — build the four pictures (removing an earlier build) and start the frame loop.</summary>
    void GrhCurveInit()
    {
        ClearTweens("gc.");
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (g.name.StartsWith("GRH curve", StringComparison.Ordinal)) Destroy(g.gameObject);
        }

        GcScene s = new();
        gcScene = s;
        GcBuildClock(s);
        GcBuildLattice(s);
        GcBuildCounts(s);
        GcBuildPowers(s);
        StartCoroutine(GcLoop(s));
    }

    /// <summary>The curve world has no verbs of its own: everything is a parameter (exp:tw:gc.…).</summary>
    bool GrhCurveCommand(string verb, string[] args) => false;

    IEnumerator GcLoop(GcScene s)
    {
        while (s == gcScene && s.Alive)
        {
            GcUpdate(s);
            yield return null;
        }
    }

    GcLabel GcNewLabel(Transform parent, string text, Vector3 pos, float size, Color colour, TextAlignmentOptions align, bool outline = false)
    {
        Vector3 at = GcLift(pos);
        TextBox b = ExpLabelWide(parent, text, at, size, colour, align);
        if (outline) Outline(b.TextField, .2f);
        GcLabel l = new(b, size * LabelBoost * .1f, colour, at);
        l.W = GcWidth(text, l.Em);
        return l;
    }

    void GcBuildClock(GcScene s)
    {
        Vector3 o = GrhCurveOrigin;
        s.Clock = ExpGroup("GRH curve clock").transform;
        s.Dial = new LiveMesh(s.Clock, "dial", Factory.NoGlow, -11);
        s.Spokes = new LiveMesh(s.Clock, "spokes", Factory.SoftGlowIntensity, -10);
        List<Vector3> sp = new(), ip = new();
        List<Color> sc = new(), ic = new();
        List<float> ss = new(), isz = new();
        foreach (int p in GrhData.CurveP)
        {
            if (p < 7 || p >= 500) continue;
            if (p % 3 == 1)
            {
                sp.Add(GcClockPos(p));
                sc.Add(GrhGold);
                ss.Add(.26f);
            }
            else
            {
                ip.Add(GcClockPos(p));
                ic.Add(Color.white); // tinted gold → cyan by gc.sort
                isz.Add(.26f);
            }
        }

        MeshRenderer split = ExpPointCloud(s.Clock, "primes 1 mod 3", sp, sc, ss, Factory.SoftGlowIntensity);
        MeshRenderer inert = ExpPointCloud(s.Clock, "primes 2 mod 3", ip, ic, isz, Factory.SoftGlowIntensity);
        split.sortingOrder = inert.sortingOrder = -9;
        s.DialTint = new GcTint(s.Dial.Renderer);
        s.SpokeTint = new GcTint(s.Spokes.Renderer);
        s.SplitTint = new GcTint(split);
        s.InertTint = new GcTint(inert);
        s.Hours = new GcLabel[30];
        for (int h = 1; h <= 30; h++)
            s.Hours[h - 1] = GcNewLabel(s.Clock, h.ToString(CultureInfo.InvariantCulture), o + (Vector3)(GcHourDir(h) * GcHourR), GcHourSize, GrhAxis,
                TextAlignmentOptions.Center);
        // each under the middle hour of its family (13 and 17, whose neighbours 12, 14, 16 and 18 hold no primes), outside the
        // hour numbers
        s.SortSplit = GcNewLabel(s.Clock, "p + 1 − a points", o + GcHourDir(13) * GcSortR, GcSortSize, GrhGold, TextAlignmentOptions.Center);
        s.SortInert = GcNewLabel(s.Clock, "p + 1 points", o + GcHourDir(17) * GcSortR, GcSortSize, GrhCyan, TextAlignmentOptions.Center);
        s.CountLabels = new GcLabel[GcCountP.Length];
        for (int i = 0; i < GcCountP.Length; i++)
        {
            int p = GcCountP[i], idx = Array.BinarySearch(GrhData.CurveP, p);
            string text = GcI(p) + ": " + GcI(p + 1 - GrhData.CurveA[idx]);
            s.CountLabels[i] = GcNewLabel(s.Clock, text, GcClockPos(p) + (Vector3)GcCountAt[i], GcCountSize, GrhGold, TextAlignmentOptions.Center);
        }
    }

    void GcBuildLattice(GcScene s)
    {
        Vector3 c2 = GrhCurveOrigin + GcLatticeAt;
        s.Lattice = ExpGroup("GRH curve lattice").transform;
        List<Vector3> pts = new();
        List<Color> cols = new();
        List<float> sizes = new();
        for (int u = -14; u <= 14; u++)
        for (int v = -14; v <= 14; v++)
        {
            if (u * u - u * v + v * v > GcNormMax) continue;
            pts.Add(c2 + (Vector3)(GcEis(u, v) * GcL));
            cols.Add(new Color(.82f, .85f, 1f, .6f));
            sizes.Add(u == 0 && v == 0 ? .2f : .13f);
        }

        MeshRenderer dots = ExpPointCloud(s.Lattice, "points", pts, cols, sizes, Factory.NoGlow);
        dots.sortingOrder = -12;
        s.DotsTint = new GcTint(dots);
        s.Axes = new LiveMesh(s.Lattice, "axes", Factory.NoGlow, -13);
        s.AxesTint = new GcTint(s.Axes.Renderer);

        s.Circle = ExpGroup("GRH curve circle").transform;
        s.Circles = new LiveMesh(s.Circle, "circles", Factory.SoftGlowIntensity, -8);
        s.Frob = new LiveMesh(s.Circle, "frobenius", Factory.GlowIntensity, -5);
        s.CirclesTint = new GcTint(s.Circles.Renderer);
        s.FrobTint = new GcTint(s.Frob.Renderer);
        s.Alpha = GcNewLabel(s.Circle, "α", c2, GcGreekSize, GrhGold, TextAlignmentOptions.Center, true);
        s.Conj = GcNewLabel(s.Circle, "ᾱ", c2, GcGreekSize, GrhGold, TextAlignmentOptions.Center, true);

        s.Drop = ExpGroup("GRH curve drop").transform;
        s.DropMesh = new LiveMesh(s.Drop, "drop", Factory.SoftGlowIntensity, -6);
        s.DropTint = new GcTint(s.DropMesh.Renderer);
        s.Foot = GcNewLabel(s.Drop, "", c2, GcFootSize, Color.white, TextAlignmentOptions.Left, true);
        s.Readout = GcNewLabel(s.Drop, "", c2, GcReadSize, Color.white, TextAlignmentOptions.Center, true);

        s.Wind = ExpGroup("GRH curve wind").transform;
        s.Line = new LiveMesh(s.Wind, "line", Factory.GlowIntensity, -7);
        s.LineTint = new GcTint(s.Line.Renderer);
        s.ReLabel = GcNewLabel(s.Wind, "Re s = ½", c2, GcReSize, Color.white, TextAlignmentOptions.Right, true);
        s.TurnLabel = GcNewLabel(s.Wind, "one turn of the circle\n= 2π / log p of height", c2, GcTurnSize, Color.white, TextAlignmentOptions.Left, true);
        s.LandLabel = GcNewLabel(s.Wind, "every zero lands on α or ᾱ", c2, GcLandSize, GrhGold, TextAlignmentOptions.Center, true);
    }

    void GcBuildCounts(GcScene s)
    {
        Vector3 c3 = GrhCurveOrigin + GcCountsAt;
        s.Counts = ExpGroup("GRH curve counts").transform;
        GrhChart c = s.Chart = GrhNewChart(s.Counts, "chart", c3, 44f, 36f, 0f, 1000f, -70f, 70f);
        s.Frame = new LiveMesh(c.Root, "frame", Factory.NoGlow, -9);
        s.Dots = new LiveMesh(c.Root, "dots", Factory.SoftGlowIntensity, -7);
        s.FrameTint = new GcTint(s.Frame.Renderer);
        s.ChartDotsTint = new GcTint(s.Dots.Renderer);
        // tick labels just clear of their ticks (GrhXTicks/GrhYTicks would put them about five units off at these sizes)
        float em = GcTickSize * LabelBoost * .1f;
        foreach (double x in GcXTicks)
            s.ChartLabels.Add(GcNewLabel(c.Root, GrhNum(x), c.P(x, c.Y0) + Vector3.down * (.8f + .62f * em), GcTickSize, GrhAxis, TextAlignmentOptions.Center));
        foreach (double y in GcYTicks)
            s.ChartLabels.Add(GcNewLabel(c.Root, GcI((long)y), c.P(c.X0, y) + Vector3.left * (.8f + .35f * em), GcTickSize, GrhAxis, TextAlignmentOptions.Right));
        // the axis's name after "1000"
        float half1000 = GcWidth(GrhNum(1000), em) * .5f;
        s.ChartLabels.Add(GcNewLabel(c.Root, "p", c.P(c.X1, c.Y0) + new Vector3(half1000 + .55f * em, -(.8f + .62f * em), 0f), GcTickSize, GrhAxis,
            TextAlignmentOptions.Left));
        // the band's name in the empty corner above its rising left end; the title over the chart
        s.ChartLabels.Add(GcNewLabel(c.Root, "±2√p  (Hasse, 1933)", c.P(60, 50), GcBandSize, Color.white, TextAlignmentOptions.Left));
        s.ChartLabels.Add(GcNewLabel(c.Root, "#E(F<sub>p</sub>) − (p + 1)  for y² = x³ + 1", c3 + new Vector3(0f, c.H * .5f + 2.7f, 0f), GcTitleSize,
            Color.white, TextAlignmentOptions.Center));
    }

    void GcBuildPowers(GcScene s)
    {
        Vector3 c4 = GrhCurveOrigin + GcPowersAt;
        s.Powers = ExpGroup("GRH curve powers").transform;
        s.Unit = new LiveMesh(s.Powers, "circle", Factory.SoftGlowIntensity, -9);
        s.Walk = new LiveMesh(s.Powers, "walk", Factory.GlowIntensity, -7);
        s.UnitTint = new GcTint(s.Unit.Renderer);
        s.WalkTint = new GcTint(s.Walk.Renderer);
        for (int k = 0; k < 3; k++) s.Index[k] = GcNewLabel(s.Powers, GcI(k + 1), c4, GcIndexSize, GrhGold, TextAlignmentOptions.Center);
        for (int k = 0; k < 4; k++)
            s.Rows[k] = GcNewLabel(s.Powers, "", c4 + new Vector3(18f, 3.9f - 2.6f * k, 0f), GcRowSize, Color.white, TextAlignmentOptions.Left);
        s.Ghost = ExpGroup("GRH curve ghost").transform;
        s.GhostMesh = new LiveMesh(s.Ghost, "ghost", Factory.GlowIntensity, -6);
        s.GhostTint = new GcTint(s.GhostMesh.Renderer);
        s.GhostLabel = GcNewLabel(s.Ghost, "off the circle: a spiral", c4, GcGhostSize, GrhRed, TextAlignmentOptions.Center);
    }

    // ---- the frame ------------------------------------------------------------------------------------------------------

    void GcUpdate(GcScene s)
    {
        // every parameter, every frame: a key read for the first time records its default, so its first tween eases from it
        float clock = Mathf.Clamp01(Tw("gc.clock", 0f)), sort = Mathf.Clamp01(Tw("gc.sort", 0f)), counts1 = Mathf.Clamp01(Tw("gc.counts1", 0f));
        float lattice = Mathf.Clamp01(Tw("gc.lattice", 0f)), pTw = Tw("gc.p", 7f), pStep = Tw("gc.pstep", -1f);
        float circle = Mathf.Clamp01(Tw("gc.circle", 1f)), drop = Mathf.Clamp01(Tw("gc.drop", 0f)), line = Mathf.Clamp01(Tw("gc.line", 0f));
        float wind = Mathf.Clamp01(Tw("gc.wind", 0f)), counts = Mathf.Clamp01(Tw("gc.counts", 0f)), countsX = Tw("gc.countsx", 1000f);
        float powers = Mathf.Clamp01(Tw("gc.powers", 0f)), k = Mathf.Clamp(Tw("gc.k", 0f), 0f, GcMaxK), ghost = Mathf.Clamp01(Tw("gc.ghost", 0f));
        float rows = Mathf.Clamp01(Tw("gc.rows", 1f));
        int pi = GcPrimeIndex(pTw, pStep);
        s.PIndex = pi;
        s.WindF = wind;
        s.K = k;
        s.GhostF = ghost;
        Camera cam = Camera.main;
        Vector3 eye = cam != null ? cam.transform.position : GrhCurveOrigin + Vector3.back * 100f;
        GcClockFrame(s, clock, sort, counts1, eye);
        GcLatticeFrame(s, pi, lattice, circle, drop, line, wind, eye);
        GcCountsFrame(s, counts, countsX, eye);
        GcPowersFrame(s, pi, powers, k, ghost, rows, eye);
    }

    void GcClockFrame(GcScene s, float clock, float sort, float counts1, Vector3 eye)
    {
        Vector3 o = GrhCurveOrigin;
        Color inert = Color.Lerp(GrhGold, GrhCyan, sort);
        s.DialTint.Set(clock);
        s.SpokeTint.Set(clock);
        s.SplitTint.Set(clock);
        s.InertTint.Set(new Color(inert.r, inert.g, inert.b, clock));
        if (clock > .002f)
        {
            float w = GcLineWidth(eye, o);
            ulong sig = GcSig(GcSig0, w, 1000f);
            if (sig != s.DialSig)
            {
                s.DialSig = sig;
                Color grey = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .85f);
                s.Dial.Begin();
                GcRing(s.Dial, o, GcClockR, grey, w * .9f, 180);
                for (int h = 1; h <= 30; h++)
                {
                    Vector3 d = GcHourDir(h);
                    s.Dial.Seg(o + d * (GcClockR - .7f), o + d * (GcClockR + .7f), grey, w * .9f);
                }

                s.Dial.End();
            }

            sig = GcSig(GcSig(GcSig0, w, 1000f), sort, 1000f);
            if (sig != s.SpokeSig)
            {
                s.SpokeSig = sig;
                s.Spokes.Begin();
                foreach (int h in GrhData.Hours)
                {
                    Vector3 d = GcHourDir(h);
                    Color c = h % 3 == 1 ? GrhGold : inert;
                    c.a = .6f;
                    s.Spokes.Seg(o + d * GcSpokeIn, o + d * GcClockR, c, w);
                }

                s.Spokes.End();
            }
        }

        foreach (GcLabel h in s.Hours) h.Show(clock);
        s.SortSplit.Show(sort * clock);
        s.SortInert.Show(sort * clock);
        for (int i = 0; i < GcCountP.Length; i++)
        {
            GcLabel l = s.CountLabels[i];
            l.Show(GcLift(GcClockPos(GcCountP[i]) + (Vector3)GcCountAt[i]), GcCountP[i] % 3 == 1 ? GrhGold : inert, counts1 * clock);
        }
    }

    void GcLatticeFrame(GcScene s, int pi, float lattice, float circle, float drop, float line, float wind, Vector3 eye)
    {
        Vector3 c2 = GrhCurveOrigin + GcLatticeAt;
        int p = GrhData.CurveP[pi];
        bool split = p % 3 == 1;
        float r = GcL * Mathf.Sqrt(p);
        Vector2 al = GcAlpha(pi), cj = new(al.x, -al.y);
        float theta = Mathf.Atan2(al.y, al.x);
        Color pc = split ? GrhGold : GrhCyan;
        float w = GcLineWidth(eye, c2);
        // gc.lattice is the picture's master switch: every piece of it fades with the lattice
        float circleA = circle * lattice;
        if (pi != s.TextFor)
        {
            s.TextFor = pi;
            int a = GrhData.CurveA[pi];
            string ps = GcI(p);
            s.Alpha.SetText(split ? "α" : "i√p");
            s.Conj.SetText(split ? "ᾱ" : "−i√p");
            // on a dark band: it sits inside the circle, among the lattice's dots
            s.Foot.SetText("<mark=#000000C8>Re α = a/2 = " + GcI(a / 2) + "</mark>");
            s.Readout.SetText(split
                ? "p = " + ps + ":   a = " + GcI(a) + ",   #E(F<sub>" + ps + "</sub>) = " + ps + " + 1 " + (a < 0 ? "+ " : "− ") + GcI(Math.Abs(a)) + " = " + GcI(p + 1 - a)
                : "p = " + ps + ":   a = 0,   #E(F<sub>" + ps + "</sub>) = " + ps + " + 1 = " + GcI(p + 1));
            s.LandLabel.SetText(split ? "every zero lands on α or ᾱ" : "every zero lands on ±i√p");
        }

        // the lattice and its axes
        s.DotsTint.Set(lattice);
        if (s.AxesTint.Set(lattice))
        {
            ulong sig = GcSig(GcSig0, w, 1000f);
            if (sig != s.AxesSig)
            {
                s.AxesSig = sig;
                Color axis = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .5f);
                s.Axes.Begin();
                s.Axes.Seg(c2 + new Vector3(-27.5f, 0f, .02f), c2 + new Vector3(27.5f, 0f, .02f), axis, w * .7f);
                s.Axes.Seg(c2 + new Vector3(0f, -27.5f, .02f), c2 + new Vector3(0f, 27.5f, .02f), axis, w * .7f);
                s.Axes.End();
            }
        }

        // the circle of radius √p, its lattice points, the smaller primes' circles faintly; α and ᾱ
        if (s.CirclesTint.Set(circleA))
        {
            ulong sig = GcSig(GcSig(GcSig0, pi, 1f), w, 1000f);
            if (sig != s.CirclesSig)
            {
                s.CirclesSig = sig;
                s.Circles.Begin();
                for (int j = 0; j < pi; j++)
                {
                    int q = GrhData.CurveP[j];
                    Color fc = q % 3 == 1 ? GrhGold : GrhCyan;
                    fc.a = .12f;
                    float rq = GcL * Mathf.Sqrt(q);
                    GcRing(s.Circles, c2, rq, fc, w * .8f, Mathf.Clamp(Mathf.RoundToInt(rq * 5f), 48, 160));
                }

                GcRing(s.Circles, c2, r, pc, w * 1.2f, Mathf.Clamp(Mathf.RoundToInt(r * 8f), 72, 240));
                if (split)
                {
                    // the 12 points of norm p: α and ᾱ times the six units, the powers of 1 + ω = e^{iπ/3}
                    // ((1 + ω)(x + yω) = (x − y) + xω, as ω² = −1 − ω)
                    long u = GrhData.CurveU[pi], v = GrhData.CurveV[pi];
                    for (int f = 0; f < 2; f++)
                    {
                        long x = f == 0 ? u : u - v, y = f == 0 ? v : -v;
                        for (int e = 0; e < 6; e++)
                        {
                            GcRing(s.Circles, c2 + (Vector3)(GcEis(x, y) * GcL), .6f, GrhGold, w * .7f, 16);
                            (x, y) = (x - y, x);
                        }
                    }
                }

                s.Circles.End();
            }
        }

        if (s.FrobTint.Set(circleA))
        {
            ulong sig = GcSig(GcSig0, pi, 1f);
            if (sig != s.FrobSig)
            {
                s.FrobSig = sig;
                s.Frob.Begin();
                GcDisc(s.Frob, c2 + (Vector3)al + Vector3.back * .05f, .42f, pc, 14);
                GcDisc(s.Frob, c2 + (Vector3)cj + Vector3.back * .05f, .42f, pc, 14);
                s.Frob.End();
            }
        }

        // the line's state, which the labels near it need
        float ext = line, lineA = Mathf.Clamp01(line * 4f), kappa = wind / r, sFull = 3f * Mathf.PI * r, sMax = sFull * ext;
        float straight = lineA * (1f - Mathf.SmoothStep(0f, 1f, wind / .35f));
        GcGreekLabel(s.Alpha, c2, al, r, pc, circleA, straight);
        GcGreekLabel(s.Conj, c2, cj, r, pc, circleA, straight);

        // the drop from α to the real axis, x = a/2 at its foot, the count under the lattice
        float dropLen = Mathf.SmoothStep(0f, 1f, drop / .6f), dropText = Mathf.Clamp01((drop - .55f) / .45f);
        if (s.DropTint.Set(Mathf.Clamp01(drop * 5f) * lattice))
        {
            ulong sig = GcSig(GcSig(GcSig(GcSig0, pi, 1f), dropLen, 1000f), w, 1000f);
            if (sig != s.DropSig)
            {
                s.DropSig = sig;
                Color white = new(1f, 1f, 1f, .9f);
                s.DropMesh.Begin();
                Vector3 top = c2 + (Vector3)al + Vector3.back * .04f, foot = c2 + new Vector3(al.x, 0f, -.04f);
                GcDashed(s.DropMesh, top, Vector3.Lerp(top, foot, dropLen), white, w * .9f, .5f, .32f);
                if (dropLen > .99f) s.DropMesh.Seg(foot + Vector3.down * .45f, foot + Vector3.up * .45f, Color.white, w * 1.1f);
                s.DropMesh.End();
            }
        }

        // the foot's label below the axis, reaching in toward the centre so it stays inside the circle (ᾱ is under the foot)
        float footY = -.3f - .76f * s.Foot.Em;
        Vector3 footAt = al.x < -.3f ? new Vector3(al.x + .6f, footY, 0f)
            : al.x > .3f ? new Vector3(al.x - .6f - s.Foot.W, footY, 0f)
            : new Vector3(-s.Foot.W * .5f, footY, 0f);
        s.Foot.Show(GcLift(c2 + footAt), dropText * lattice);
        // the count under the lattice; while the line stands straight at x = R it moves left of it
        float shift = Mathf.Min(0f, r - 1.6f - s.Readout.W * .5f) * straight;
        s.Readout.Show(GcLift(c2 + new Vector3(shift, -28.6f, 0f)), dropText * lattice);

        // the critical line, its ticks at the zeros, and its labels
        float fade = 1f - Mathf.Clamp01(wind / .5f);
        float s1 = r * theta, s2 = r * (theta + 2f * Mathf.PI), sMid = (s1 + s2) * .5f;
        float gapVis = fade * Mathf.Clamp01((sMax - s2) / (.15f * r) + .2f), gapA = lineA * gapVis;
        if (s.LineTint.Set(lineA * lattice))
        {
            ulong sig = GcSig(GcSig(GcSig(GcSig(GcSig0, pi, 1f), ext, 10000f), wind, 10000f), w, 1000f);
            sig = GcSig(sig, gapVis, 100f);
            if (sig != s.LineSig)
            {
                s.LineSig = sig;
                s.Line.Begin();
                int n = Mathf.Max(8, Mathf.CeilToInt(720f * ext));
                Vector3 prev = c2 + (Vector3)GcLinePoint(r, kappa, -sMax);
                for (int i = 1; i <= n; i++)
                {
                    Vector3 q = c2 + (Vector3)GcLinePoint(r, kappa, -sMax + 2f * sMax * i / n);
                    s.Line.Seg(prev, q, Color.white, w * 1.3f);
                    prev = q;
                }

                for (int f = -1; f <= 1; f += 2)
                for (int j = -2; j <= 2; j++)
                {
                    float st = r * (f * theta + 2f * Mathf.PI * j);
                    if (Mathf.Abs(st) > sMax || Mathf.Abs(st) > sFull) continue;
                    Vector3 at = c2 + (Vector3)GcLinePoint(r, kappa, st) + Vector3.back * .03f, nn = GcLineNormal(kappa, st) * .8f;
                    s.Line.Seg(at - nn, at + nn, GrhGold, w * 1.15f);
                }

                // a bracket over the first gap between two ticks of α's family, beside the label
                if (gapVis > .002f)
                {
                    Color bc = new(1f, 1f, 1f, .6f * gapVis);
                    Vector3 b0 = default;
                    for (int i = 0; i <= 32; i++)
                    {
                        float sb = Mathf.Lerp(s1 + .3f, s2 - .3f, i / 32f);
                        Vector3 b = c2 + (Vector3)(GcLinePoint(r, kappa, sb) + GcLineNormal(kappa, sb) * 1.7f);
                        if (i > 0) s.Line.Seg(b0, b, bc, w * .7f);
                        b0 = b;
                    }

                    for (int e = 0; e < 2; e++)
                    {
                        float sb = e == 0 ? s1 + .3f : s2 - .3f;
                        Vector2 lp = GcLinePoint(r, kappa, sb), nn = GcLineNormal(kappa, sb);
                        s.Line.Seg(c2 + (Vector3)(lp + nn * 1.7f), c2 + (Vector3)(lp + nn * 1.2f), bc, w * .7f);
                    }
                }

                s.Line.End();
            }
        }

        float sRe = sFull - 2.4f;
        s.ReLabel.Show(GcLift(c2 + (Vector3)(GcLinePoint(r, kappa, sRe) - GcLineNormal(kappa, sRe) * 1.5f)),
            lineA * lattice * fade * Mathf.Clamp01((ext - .9f) / .1f));
        s.TurnLabel.Show(GcLift(c2 + (Vector3)(GcLinePoint(r, kappa, sMid) + GcLineNormal(kappa, sMid) * 2.4f)), gapA * lattice);
        float land = lineA * lattice * Mathf.Clamp01((wind - .8f) / .2f) * Mathf.Clamp01((ext - .9f) / .1f);
        s.LandLabel.Show(GcLift(c2 + new Vector3(al.x, r + 4.4f, 0f)), land);
    }

    /// <summary>
    /// α's (or ᾱ's) label just outside the circle; while the straight line stands at x = R and the label would reach it
    /// (α near the real axis), just inside instead.
    /// </summary>
    void GcGreekLabel(GcLabel l, Vector3 c2, Vector2 at, float r, Color colour, float alpha, float straight)
    {
        Vector2 dir = at.normalized;
        float h = .9f * l.Em, d = l.W * .5f * Mathf.Abs(dir.x) + h * .5f * Mathf.Abs(dir.y) + 1.35f;
        Vector2 pos = at + dir * d;
        if (straight > .01f && pos.x + l.W * .5f > r - .7f) pos = at - dir * d;
        l.Show(GcLift(c2 + (Vector3)pos), colour, alpha);
    }

    void GcCountsFrame(GcScene s, float counts, float countsX, Vector3 eye)
    {
        GrhChart c = s.Chart;
        Vector3 c3 = GrhCurveOrigin + GcCountsAt;
        s.ChartDotsTint.Set(counts);
        if (s.FrameTint.Set(counts))
        {
            float w = GcLineWidth(eye, c3);
            ulong sig = GcSig(GcSig0, w, 1000f);
            if (sig != s.FrameSig)
            {
                s.FrameSig = sig;
                s.Frame.Begin();
                GrhAxes(c, s.Frame, w);
                Color tick = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f);
                foreach (double x in GcXTicks) s.Frame.Seg(c.P(x, c.Y0), c.P(x, c.Y0) + Vector3.down * .8f, tick, w * .9f);
                foreach (double y in GcYTicks) s.Frame.Seg(c.P(c.X0, y), c.P(c.X0, y) + Vector3.left * .8f, tick, w * .9f);
                // the band ±2√p sampled every 5, dashed (three samples on, three off), over a faint fill
                Color edge = new(1f, 1f, 1f, .85f), fill = new(1f, 1f, 1f, .045f);
                for (int i = 0; i < 200; i++)
                {
                    double x0 = 5 * i, x1 = 5 * (i + 1), y0 = 2 * Math.Sqrt(x0), y1 = 2 * Math.Sqrt(x1);
                    s.Frame.Quad(c.P(x0, -y0, -.05f), c.P(x1, -y1, -.05f), c.P(x1, y1, -.05f), c.P(x0, y0, -.05f), fill);
                    if (i / 3 % 2 == 1) continue;
                    s.Frame.Seg(c.P(x0, y0), c.P(x1, y1), edge, w);
                    s.Frame.Seg(c.P(x0, -y0), c.P(x1, -y1), edge, w);
                }

                s.Frame.End();
            }

            int shown = GcPrimesUpTo(countsX);
            sig = GcSig(GcSig0, shown, 1f);
            if (sig != s.ChartDotsSig)
            {
                s.ChartDotsSig = sig;
                s.Dots.Begin();
                for (int i = 0; i < shown; i++)
                {
                    int p = GrhData.CurveP[i];
                    bool split = p % 3 == 1;
                    GcDisc(s.Dots, c.P(p, -GrhData.CurveA[i], .1f), split ? .3f : .22f, split ? GrhGold : GrhCyan, 8);
                }

                s.Dots.End();
            }
        }

        foreach (GcLabel l in s.ChartLabels) l.Show(counts);
    }

    void GcPowersFrame(GcScene s, int pi, float powers, float k, float ghost, float rows, Vector3 eye)
    {
        Vector3 c4 = GrhCurveOrigin + GcPowersAt;
        int qi = GrhData.CurveP[pi] % 3 == 1 ? pi : 1; // p = 7 when the current prime is ≡ 2 mod 3
        float theta = GcTheta(qi), w = GcLineWidth(eye, c4);
        int full = Mathf.FloorToInt(k);
        if (qi != s.RowsFor)
        {
            s.RowsFor = qi;
            for (int j = 0; j < 4; j++) s.Rows[j].SetText(GcPowerRow(qi, j + 1));
        }

        if (s.UnitTint.Set(powers))
        {
            ulong sig = GcSig(GcSig0, w, 1000f);
            if (sig != s.UnitSig)
            {
                s.UnitSig = sig;
                s.Unit.Begin();
                GcRing(s.Unit, c4, GcU, new Color(GrhGold.r, GrhGold.g, GrhGold.b, .35f), w * .9f, 160);
                Color axis = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f);
                s.Unit.Seg(c4 + new Vector3(-.6f, 0f, 0f), c4 + new Vector3(.6f, 0f, 0f), axis, w * .8f);
                s.Unit.Seg(c4 + new Vector3(0f, -.6f, 0f), c4 + new Vector3(0f, .6f, 0f), axis, w * .8f);
                s.Unit.End();
            }
        }

        if (s.WalkTint.Set(powers))
        {
            ulong sig = GcSig(GcSig(GcSig(GcSig0, qi, 1f), k, 10000f), w, 1000f);
            if (sig != s.WalkSig)
            {
                s.WalkSig = sig;
                s.Walk.Begin();
                GcWalk(s.Walk, c4, theta, 1f, k, GrhGold, w);
                s.Walk.End();
            }
        }

        for (int j = 1; j <= 3; j++)
        {
            Vector2 z = GcPowerPoint(theta, j, 1f);
            GcLabel l = s.Index[j - 1];
            Vector2 dir = z.normalized;
            float d = l.W * .5f * Mathf.Abs(dir.x) + .45f * l.Em * Mathf.Abs(dir.y) + .9f;
            l.Show(GcLift(c4 + (Vector3)(z + dir * d)), powers * Mathf.Clamp01(k - (j - 1)) * (1f - ghost));
        }

        float ghostA = powers * ghost;
        if (s.GhostTint.Set(ghostA))
        {
            ulong sig = GcSig(GcSig(GcSig(GcSig(GcSig0, qi, 1f), k, 10000f), ghost, 10000f), w, 1000f);
            if (sig != s.GhostSig)
            {
                s.GhostSig = sig;
                s.GhostMesh.Begin();
                GcWalk(s.GhostMesh, c4, theta, 1f + .07f * ghost, k, GrhRed, w);
                s.GhostMesh.End();
            }
        }

        // the ghost's label just outside its outermost whole point
        int jg = Mathf.Max(1, full);
        Vector2 g = GcPowerPoint(theta, jg, 1f + .07f * ghost), gd = g.normalized;
        float dg = s.GhostLabel.W * .5f * Mathf.Abs(gd.x) + .45f * s.GhostLabel.Em * Mathf.Abs(gd.y) + 1.1f;
        s.GhostLabel.Show(GcLift(c4 + (Vector3)(g + gd * dg)), ghostA * Mathf.Clamp01(k));

        // the counts over F_{p^k}, one row per power so far; a row the ghost would cross fades out as the ghost comes in
        ulong csig = GcSig(GcSig(GcSig0, qi, 1f), k, 10000f);
        if (csig != s.ClashSig)
        {
            s.ClashSig = csig;
            GcRowClashes(s, theta, k);
        }

        for (int j = 1; j <= 4; j++) s.Rows[j - 1].Show(powers * rows * Mathf.Clamp01(k - (j - 1)) * (s.RowClash[j - 1] ? 1f - ghost : 1f));
    }

    /// <summary>Which rows of counts the ghost at full strength (modulus 1.07) would cross with a chord, a point or its label.</summary>
    static void GcRowClashes(GcScene s, float theta, float k)
    {
        const float rho = 1.07f;
        int full = Mathf.FloorToInt(k), last = Mathf.Min(GcMaxK, Mathf.CeilToInt(k));
        GcLabel gl = s.GhostLabel;
        Vector2 g = GcPowerPoint(theta, Mathf.Max(1, full), rho), gd = g.normalized;
        Vector2 gc = g + gd * (gl.W * .5f * Mathf.Abs(gd.x) + .45f * gl.Em * Mathf.Abs(gd.y) + 1.1f);
        Rect label = new(gc.x - gl.W * .5f, gc.y - .56f * gl.Em, gl.W, .94f * gl.Em);
        for (int r = 0; r < 4; r++)
        {
            GcLabel row = s.Rows[r];
            Rect box = new(17.7f, 3.9f - 2.6f * r - .56f * row.Em - .3f, row.W + .6f, .94f * row.Em + .6f);
            Rect dots = new(box.xMin - .4f, box.yMin - .4f, box.width + .8f, box.height + .8f);
            bool hit = k > 0f && box.Overlaps(label);
            for (int j = 1; j <= last && !hit; j++)
            {
                Vector2 a = GcPowerPoint(theta, j, rho);
                hit = dots.Contains(a) || (j < last && GcSegHitsBox(a, GcPowerPoint(theta, j + 1, rho), box));
            }

            s.RowClash[r] = hit;
        }
    }

    /// <summary>Whether the segment ab meets the rectangle (Liang–Barsky).</summary>
    static bool GcSegHitsBox(Vector2 a, Vector2 b, Rect r)
    {
        float t0 = 0f, t1 = 1f, dx = b.x - a.x, dy = b.y - a.y;
        return GcClip(-dx, a.x - r.xMin, ref t0, ref t1) && GcClip(dx, r.xMax - a.x, ref t0, ref t1) &&
               GcClip(-dy, a.y - r.yMin, ref t0, ref t1) && GcClip(dy, r.yMax - a.y, ref t0, ref t1);
    }

    static bool GcClip(float p, float q, ref float t0, ref float t1)
    {
        if (Mathf.Abs(p) < 1e-9f) return q >= 0f;
        float t = q / p;
        if (p < 0f)
        {
            if (t > t1) return false;
            if (t > t0) t0 = t;
        }
        else
        {
            if (t < t0) return false;
            if (t < t1) t1 = t;
        }

        return true;
    }

    /// <summary>The points (ρ e^{iθ})^j · U for j ≤ k (the newest fading in with the fraction) and the chords between them.</summary>
    static void GcWalk(LiveMesh m, Vector3 c, float theta, float rho, float k, Color col, float w)
    {
        int full = Mathf.FloorToInt(k), last = Mathf.Min(GcMaxK, Mathf.CeilToInt(k));
        float frac = k - full;
        for (int j = 1; j < last; j++)
        {
            Vector3 a = c + (Vector3)GcPowerPoint(theta, j, rho), b = c + (Vector3)GcPowerPoint(theta, j + 1, rho);
            bool newest = j + 1 > full;
            int age = last - 1 - j;
            Color cc = col;
            cc.a = Mathf.Lerp(.25f, 1f, Mathf.Pow(.78f, age));
            m.Seg(a, newest ? Vector3.Lerp(a, b, frac) : b, cc, w * 1.1f);
        }

        for (int j = 1; j <= last; j++)
        {
            Color cc = col;
            cc.a = j <= full ? 1f : frac;
            GcDisc(m, c + (Vector3)GcPowerPoint(theta, j, rho) + Vector3.back * .05f, .36f, cc, 12);
        }
    }

    // ---- callouts -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// A point of the curve world for exp:callgrh:curve/PART, as drawn now (lifted toward the camera): clock/hour=H (the rim
    /// at hour H), clock/p=P (prime P's dot), lattice/alpha, lattice/conj, lattice/foot (the foot of the drop),
    /// lattice/circle (the circle at 45° up-right), lattice/origin, wind/tick=K (the K-th tick of α's family, K = 0 the one
    /// nearest s = 0), wind/top (the line's end at s = 3πR), counts/p=P, counts/band=P (the upper band at P), powers/k=K,
    /// powers/ghost (the ghost's newest point). The number may follow "=", ":", "@", "/" or nothing. Unknown → the origin.
    /// </summary>
    Vector3 GrhCurvePoint(string part)
    {
        Vector3 o = GrhCurveOrigin;
        if (string.IsNullOrEmpty(part)) return o;
        GcScene s = gcScene;
        int pi = s != null ? s.PIndex : 1;
        float wind = s != null ? s.WindF : 0f, k = s != null ? s.K : 0f, ghost = s != null ? s.GhostF : 0f;
        string q = part.Trim().ToLowerInvariant();
        int slash = q.IndexOf('/');
        string piece = slash < 0 ? q : q.Substring(0, slash), rest = slash < 0 ? "" : q.Substring(slash + 1);
        Vector3 c2 = o + GcLatticeAt, c4 = o + GcPowersAt;
        int p = GrhData.CurveP[pi];
        float r = GcL * Mathf.Sqrt(p);
        Vector2 al = GcAlpha(pi);
        switch (piece)
        {
            case "clock":
                if (GcPartNumber(rest, "hour", out float hour)) return GcLift(o + GcHourDir(Mathf.RoundToInt(hour)) * GcClockR, .1f);
                if (GcPartNumber(rest, "p", out float cp))
                {
                    int n = Mathf.RoundToInt(cp);
                    return n >= 7 && n % 2 != 0 && n % 3 != 0 && n % 5 != 0 ? GcLift(GcClockPos(n), .1f) : o;
                }

                break;
            case "lattice":
                switch (rest)
                {
                    case "alpha": return GcLift(c2 + (Vector3)al, .1f);
                    case "conj": return GcLift(c2 + new Vector3(al.x, -al.y, 0f), .1f);
                    case "foot": return GcLift(c2 + new Vector3(al.x, 0f, 0f), .1f);
                    case "circle": return GcLift(c2 + new Vector3(r, r, 0f) * Mathf.Sqrt(.5f), .1f);
                    case "origin": return GcLift(c2, .1f);
                }

                break;
            case "wind":
            {
                float kappa = wind / r, theta = Mathf.Atan2(al.y, al.x);
                if (rest == "top") return GcLift(c2 + (Vector3)GcLinePoint(r, kappa, 3f * Mathf.PI * r), .1f);
                if (GcPartNumber(rest, "tick", out float tk))
                    return GcLift(c2 + (Vector3)GcLinePoint(r, kappa, r * (theta + 2f * Mathf.PI * Mathf.RoundToInt(tk))), .1f);
                break;
            }
            case "counts":
            {
                GrhChart c = s?.Chart;
                if (c == null) break;
                if (GcPartNumber(rest, "p", out float np))
                {
                    int i = Array.BinarySearch(GrhData.CurveP, Mathf.RoundToInt(np));
                    return i >= 0 ? c.P(GrhData.CurveP[i], -GrhData.CurveA[i], .1f) : o;
                }

                if (GcPartNumber(rest, "band", out float nb))
                {
                    double x = Mathf.Clamp(nb, 0f, 1000f);
                    return c.P(x, 2 * Math.Sqrt(x), .1f);
                }

                break;
            }
            case "powers":
            {
                int qi = p % 3 == 1 ? pi : 1;
                float theta = GcTheta(qi);
                if (rest == "ghost")
                {
                    int j = Mathf.Clamp(Mathf.CeilToInt(k), 1, GcMaxK);
                    return GcLift(c4 + (Vector3)GcPowerPoint(theta, j, 1f + .07f * ghost), .1f);
                }

                if (GcPartNumber(rest, "k", out float kk)) return GcLift(c4 + (Vector3)GcPowerPoint(theta, Mathf.Max(0, Mathf.RoundToInt(kk)), 1f), .1f);
                break;
            }
        }

        return o;
    }

    /// <summary>"NAME=N" (or NAME:N, NAME@N, NAME/N, NAMEN): the number N.</summary>
    static bool GcPartNumber(string rest, string name, out float n)
    {
        n = 0f;
        if (!rest.StartsWith(name, StringComparison.Ordinal)) return false;
        string t = rest.Substring(name.Length).TrimStart('=', ':', '@', '/', ' ').Replace('−', '-');
        return float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out n);
    }

    // ---- geometry and numbers -------------------------------------------------------------------------------------------

    static Vector3 GcLift(Vector3 p, float by = .3f) => p + Vector3.back * by;

    /// <summary>The direction of hour h on a clock of 30 hours: 30 at the top, running clockwise.</summary>
    static Vector3 GcHourDir(int h)
    {
        float a = (90f - 12f * h) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
    }

    Vector3 GcClockPos(int p) => GrhCurveOrigin + GcHourDir(p % 30) * (GcSpokeIn + 18f * Mathf.Sqrt(p / 500f));

    /// <summary>u + vω in the plane (ω = −½ + i√3/2).</summary>
    static Vector2 GcEis(long u, long v) => new((float)(u - v * .5), (float)(v * Math.Sqrt(3) * .5));

    /// <summary>Frobenius for CurveP[i] in world units (the lattice's unit is GcL): u + vω for p ≡ 1 mod 3, i√p otherwise.</summary>
    static Vector2 GcAlpha(int i)
    {
        int p = GrhData.CurveP[i];
        return p % 3 == 1 ? GcEis(GrhData.CurveU[i], GrhData.CurveV[i]) * GcL : new Vector2(0f, GcL * Mathf.Sqrt(p));
    }

    static float GcTheta(int i)
    {
        Vector2 a = GcAlpha(i);
        return Mathf.Atan2(a.y, a.x);
    }

    /// <summary>(ρ e^{iθ})^j on the circle of radius GcU (ρ = 1) or the ghost's spiral (ρ = 1.07).</summary>
    static Vector2 GcPowerPoint(float theta, int j, float rho) => new Vector2(Mathf.Cos(j * theta), Mathf.Sin(j * theta)) * (GcU * Mathf.Pow(rho, j));

    /// <summary>The critical line wound with curvature κ: tangent to the circle of radius R at (R, 0), s its arc length.</summary>
    static Vector2 GcLinePoint(float r, float kappa, float s)
    {
        if (kappa < 1e-4f) return new Vector2(r, s);
        float a = kappa * s, h = Mathf.Sin(a * .5f);
        return new Vector2(r - 2f * h * h / kappa, Mathf.Sin(a) / kappa);
    }

    /// <summary>The line's normal at s, pointing away from its centre of curvature (to +x while it is straight).</summary>
    static Vector2 GcLineNormal(float kappa, float s) => kappa < 1e-4f ? Vector2.right : new Vector2(Mathf.Cos(kappa * s), Mathf.Sin(kappa * s));

    /// <summary>The current prime's index in CurveP: CurveP[round(gc.pstep)] if gc.pstep ≥ 0, else the largest p ≤ round(gc.p).</summary>
    static int GcPrimeIndex(float p, float step)
    {
        int n = GrhData.CurveP.Length;
        if (step >= 0f) return Mathf.Clamp(Mathf.RoundToInt(step), 0, n - 1);
        int i = Array.BinarySearch(GrhData.CurveP, Mathf.RoundToInt(p));
        if (i < 0) i = ~i - 1;
        return Mathf.Clamp(i, 0, n - 1);
    }

    /// <summary>How many primes of the table are ≤ x.</summary>
    static int GcPrimesUpTo(float x)
    {
        int i = Array.BinarySearch(GrhData.CurveP, Mathf.FloorToInt(x));
        return i >= 0 ? i + 1 : ~i;
    }

    /// <summary>"F_q:  q + 1 ∓ t = #E(F_q)" for q = p^k, t = α^k + ᾱ^k = 2 Re α^k, exact (Eisenstein integers in long).</summary>
    static string GcPowerRow(int i, int k)
    {
        long p = GrhData.CurveP[i], u = GrhData.CurveU[i], v = GrhData.CurveV[i], x = 1, y = 0, q = 1;
        for (int j = 0; j < k; j++)
        {
            // (x + yω)(u + vω) = (xu − yv) + (xv + yu − yv)ω, as ω² = −1 − ω
            (x, y) = (x * u - y * v, x * v + y * u - y * v);
            q *= p;
        }

        long t = 2 * x - y;
        string qs = GrhNum(q);
        string sum = t == 0 ? qs + " + 1" : qs + " + 1 " + (t < 0 ? "+ " : "− ") + GrhNum(Math.Abs(t));
        return "F<sub>" + qs + "</sub>:  " + sum + " = " + GrhNum(q + 1 - t);
    }

    static string GcI(long v) => v < 0 ? "−" + (-v).ToString(CultureInfo.InvariantCulture) : v.ToString(CultureInfo.InvariantCulture);

    /// <summary>The line width at the zoom of a picture centred at c.</summary>
    static float GcLineWidth(Vector3 eye, Vector3 c) => Mathf.Round(Mathf.Clamp(Vector3.Distance(eye, c) * .0019f, .02f, 2f) * 1000f) / 1000f;

    const ulong GcSig0 = 14695981039346656037UL;

    /// <summary>A signature of quantised parameters (FNV-style), compared to decide whether a mesh needs rebuilding.</summary>
    static ulong GcSig(ulong h, float v, float quantum)
    {
        unchecked
        {
            return (h ^ (ulong)(long)Mathf.Round(v * quantum)) * 1099511628211UL;
        }
    }

    static void GcRing(LiveMesh m, Vector3 c, float r, Color col, float w, int n)
    {
        Vector3 prev = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= n; i++)
        {
            float a = i * 2f * Mathf.PI / n;
            Vector3 q = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            m.Seg(prev, q, col, w);
            prev = q;
        }
    }

    static void GcDisc(LiveMesh m, Vector3 c, float r, Color col, int n)
    {
        Vector3 prev = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= n; i++)
        {
            float a = i * 2f * Mathf.PI / n;
            Vector3 q = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            m.Quad(c, prev, q, q, col);
            prev = q;
        }
    }

    static void GcDashed(LiveMesh m, Vector3 a, Vector3 b, Color col, float w, float dash, float gap)
    {
        float len = Vector3.Distance(a, b);
        if (len < 1e-4f) return;
        Vector3 d = (b - a) / len;
        for (float t = 0f; t < len; t += dash + gap) m.Seg(a + d * t, a + d * Mathf.Min(t + dash, len), col, w);
    }

    /// <summary>A label's width in world units, from Liberation Sans's advances (rich-text tags skipped, sub/sup at .65).</summary>
    static float GcWidth(string s, float em)
    {
        float w = 0f, line = 0f, scale = 1f;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '<')
            {
                int j = s.IndexOf('>', i);
                if (j < 0) break;
                if (j > i + 2 && s[i + 1] == 's' && s[i + 2] == 'u') scale = .65f;
                else if (j > i + 3 && s[i + 1] == '/' && s[i + 2] == 's' && s[i + 3] == 'u') scale = 1f;
                i = j;
                continue;
            }

            if (c == '\n')
            {
                w = Mathf.Max(w, line);
                line = 0f;
                continue;
            }

            line += GcAdvance(c) * scale;
        }

        return Mathf.Max(w, line) * em;
    }

    static float GcAdvance(char c) => c switch
    {
        'i' or 'j' or 'l' => .222f,
        ' ' or '!' or ',' or '.' or '/' or ':' or ';' or 'f' or 't' or 'I' or '[' or ']' => .278f,
        'r' or '(' or ')' or '-' or '²' or '³' or '·' => .333f,
        'c' or 'k' or 's' or 'v' or 'x' or 'y' or 'z' or 'γ' or 'κ' => .5f,
        '+' or '=' or '−' or '<' or '>' => .584f,
        '±' or '√' or '≈' or '≤' => .549f,
        'α' or 'ᾱ' => .578f,
        'π' => .69f,
        'w' => .722f,
        'ω' => .781f,
        'm' => .833f,
        '½' => .834f,
        >= 'A' and <= 'Z' => .68f,
        _ => .556f,
    };
}
