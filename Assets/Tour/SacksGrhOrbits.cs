using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// The human proof's primes as loops (exp:grh:orbits; A. M. Masullo, "The Music of the Primes", 2026, after Connes and
/// Deninger): one flow x → e^u·x on u = log x, and each prime p a periodic orbit R&gt;0/p^Z, a loop of length log p. Functions
/// on loop p are Fourier series with frequencies 2πm/log p, the poles of the Euler factor (1 − p^−s)^−1 on the imaginary
/// axis: a comb. Two primes' combs share only 0 (log p / log q is irrational; nearly, at 2¹⁹ ≈ 3¹²), while in a function
/// field every comb repeats. A test function φ on (1, T) has trace Σ_k φ(p^k) on loop p, so only the prime powers below T
/// register. Three pictures in the plane of the page around O = GrhOrbitsOrigin (x right, y up; heights out of the page along
/// Vector3.back); everything starts hidden. Parameters (exp:tw:go.KEY:TO:SECONDS; every one is read every frame):
///   P1 the loops (centred at O)
///     go.loops   0 … 1: six gold circles for p = 2, 3, 5, 7, 11, 13 in a row, circumference 18·log p (radius 1.99 … 7.35),
///                3 apart, centred on y = 0, each traced counter-clockwise from its base point (a small white tick at its
///                bottom: x = 1, p, p², …) by .7; under each "p" and "length log p = …" (from .45)
///     go.flow    the flow time u = log x (default 0; any real): a white bead on each loop at angle 2π·(u mod log p)/log p,
///                counter-clockwise from the base point; as a bead passes its base point (u = k·log p, k ≥ 1) the tick
///                flashes white, fading over .4 of u (computed from u); "one flow, …" under the row fades in as |u| leaves 0
///     go.modes   0 … 1: on the loop of 3 only, its first three Fourier modes as radial ripples r = R₃ + .55·cos mθ (θ from
///                the base point), cyan, mode m drawn round the loop as go.modes runs from (m − 1)/3 to m/3, each older one
///                fading to 40 % while the next is drawn; "waves on the loop of 3: frequencies 2πm / log 3 = 5.72 m" above
///   P2 the combs (around O + (0, 63))
///     go.comb    0 … 1: the imaginary axis of s at x = −20 (t from −4 to 112, half a unit per unit of t, t = 0 at y = 36)
///                with ticks every 20, and the columns of p = 2, 3, 5, 7 at x = −14, −6, 2, 10, grow upward by .7, their gold
///                dots at t = 2πk/log p (k ≥ 0, t ≤ 110) appearing as the growth passes them; the titles 2, 3, 5, 7 and
///                "Im s" fade in by .2; then (.7 … .9) a white bar joins the four dots at t = 0 and (.8 … 1) "they meet only
///                at 0" to the right of the columns
///     go.comma   0 … 1: the closest approach of the combs of 2 and 3 (found by search: k = 12 on 2's, t = 108.78, and
///                j = 19 on 3's, t = 108.66, 0.112 apart): a soft red band across both columns at their mean height, the
///                two dots ringed, and "2¹⁹ ≈ 3¹²: the Pythagorean comma — close, never equal" right of the columns (from
///                .3; it gives way as go.ff comes in, whose panel takes its place)
///     go.ff      0 … 1: F₂(t)'s places of degree 1, 2, 3 at x = 22, 26, 30 (the panel spans 20 … 32): columns of cyan dots
///                spaced 2π/(d·log 2) = 9.065, 4.532, 3.022 growing upward by .6, cyan bars across the panel at every
///                multiple of 2π/log 2 where all three meet (.5 … .85), the title above and "deg d" under each column
///   P3 the window (around O + (0, −38))
///     go.window  0 … 1: the axis of u = log x for x from 1 to 40 at y = −41 (18 units per unit of u, from x = −33) drawn
///                by .35 with its ticks and grey labels x = 1, 2, 5, 10, 20, 40 below; the prime powers ≤ 40 as marks on it
///                (gold primes, orange powers, their numbers above, in two rows where they crowd) from .1 to .55; then
///                (.55 … 1) the test window
///     go.T       1 … 40 (default 12): the window (1, T): a translucent cyan box over 0 &lt; u &lt; log T, the bump
///                φ = sin²(πu / log T), 6 units tall, on top of it ("φ" over its peak, "T" at its right edge); every mark
///                below T glows with a white ring (flaring for .6 s as it comes in), every other mark fades to 25 %; the
///                readout under the axis lists the prime powers below T (T to a tenth)
/// Groups (exp:mute, exp:focus, exp:pulse): "GRH Orbits loops" (circles, ticks, p and lengths), "GRH Orbits beads" (beads,
/// flashes, caption), "GRH Orbits waves", "GRH Orbits t-axis", "GRH Orbits combs" (columns, dots, titles), "GRH Orbits meet",
/// "GRH Orbits comma", "GRH Orbits ff", "GRH Orbits u-axis", "GRH Orbits marks", "GRH Orbits window" (box, bump, readout),
/// and the empty "GRH Orbits" that keeps the frame loop alive (exp:mute:GRH Orbits takes them all). Verb:
/// exp:grh:orbitsflare:PART[:RADIUS[:SECONDS]], a white flare at a callout part. Callouts, exp:callgrh:orbits/PART
/// (GrhOrbitsPoint): loop:P (the top of loop P), bead:P (its bead now), base:P, comb:P:K (dot k of the comb of P), comma,
/// ff[:M] (the middle of F₂(t)'s bar M, 1 by default), window (the top of the bump), mark:N (N's place on the window's
/// axis), meet (the middle of the bar at t = 0). An action splits at ':', so write loop=3, comb/2/12, mark=16 (any
/// non-digits may separate the numbers).
/// </summary>
public partial class SacksSpiral
{
    // ---- layout, in world units from O; the page is the XY plane -----------------------------------------------------------
    // P1: the loops in a row centred on O; the base tick's half-length, the bead, the flash's span of u, the waves' amplitude
    static readonly int[] GoLoopP = { 2, 3, 5, 7, 11, 13 };
    const float GoLoopUnits = 18f, GoLoopGap = 3f, GoTickHalf = .42f, GoBeadR = .4f, GoFlashSpan = .4f, GoWaveAmp = .55f;
    // the waves go round the loop of 5, the largest of the top row (the loop of 3 was too small to count them on a phone)
    const int GoWaveLoop = 2, GoLoopSteps = 96, GoWaveSteps = 144;
    // P2: the axis, the four columns, the notes right of them, F₂(t)'s panel (its title kept left of GoFfRight)
    static readonly int[] GoCombP = { 2, 3, 5, 7 };
    static readonly float[] GoCombX = { -14f, -6f, 2f, 10f }, GoFfX = { 22f, 26f, 30f };
    // the teeth run to 122, past the comma at ≈ 109, so 5's and 7's combs do not all stop level just under it
    const float GoAxisX = -20f, GoT0Y = 36f, GoTScale = .5f, GoTMin = -4f, GoTMax = 124f, GoTDots = 122f, GoTTick = 20f;
    const float GoNoteX = 11.4f, GoFfX0 = 20f, GoFfX1 = 32f, GoFfRight = 34f, GoDotR = .42f, GoRingR = .9f, GoBandHalf = .75f;
    // P3: the axis of u = log x and its x = 1 end; the bump's height; the flare; the readout's widest line
    static readonly int[] GoWinTicks = { 1, 2, 5, 10, 20, 40 };
    const float GoWinY = -41f, GoBoxDrop = .55f, GoBumpH = 6f, GoFlareSeconds = .6f;
    // the window's axis: 18 units per unit of log x in a wide frame, 11.5 in a tall one (so it fits a 9:16 frame's width)
    static float GoWinUnits => Tall ? 11.5f : 18f;
    static float GoWinX0 => -.5f * GoWinUnits * 3.6889f;
    static float GoReadoutW => Tall ? 42f : 64f;
    const float GoMarkRowsAt = 1.1f, GoRowGap = .25f;
    const int GoWinMax = 40, GoBumpSteps = 72;
    // label sizes (font size before LabelBoost)
    const float GoPSize = 22f, GoLenSize = 10f, GoCapSize = 12f, GoWaveSize = 10f, GoTickSize = 10f, GoTitleSize = 16f;
    const float GoMeetSize = 12f, GoCommaSize = 11f, GoFfSize = 12f, GoDegSize = 9f, GoMarkSize = 10f, GoReadSize = 11f;
    const float GoPhiSize = 14f, GoTSize = 11f;
    const string GoGroup = "GRH Orbits";

    // the pictures' middles, for the zoom that sets the line widths
    static readonly Vector3[] GoFocus = { Vector3.zero, new(3f, 63f, 0f), new(0f, -38f, 0f) };
    static readonly Color GoWhite = new(.93f, .94f, 1f), GoOrange = new(1f, .6f, .25f), GoNoteRed = new(1f, .62f, .55f);
    static readonly Vector2[] GoCircle16 = GoUnit(16), GoCircle32 = GoUnit(32);

    /// <summary>A pooled label, moved and faded only when that changes (so an exp:mute or exp:focus on it holds).</summary>
    class GoLabel
    {
        public readonly TextBox Box;
        bool on = true;
        float alpha = -1f;
        Vector3 at;

        public GoLabel(TextBox box, Vector3 pos)
        {
            Box = box;
            at = pos;
        }

        public void Show(float a)
        {
            bool show = a > .01f;
            if (show != on)
            {
                on = show;
                Box.gameObject.SetActive(show);
            }

            if (!show || Mathf.Abs(a - alpha) <= .002f) return;
            alpha = a;
            Box.TextField.alpha = a;
        }

        public void Move(Vector3 pos)
        {
            if (pos == at) return;
            at = pos;
            Box.transform.position = pos;
        }
    }

    class GoScene
    {
        public Vector3 O;
        public Transform Root, LoopsG, BeadsG, WavesG, TAxisG, CombsG, MeetG, CommaG, FfG, UAxisG, MarksG, WindowG;
        public LiveMesh Loops, Beads, Waves, TAxis, Combs, Meet, Comma, Ff, UAxis, Marks, Window;

        // P1: each loop's centre (x from O), radius and length log p
        public readonly float[] LoopX = new float[6], LoopY = new float[6], LoopR = new float[6], LoopLog = new float[6];
        public readonly GoLabel[] PTags = new GoLabel[6], LenTags = new GoLabel[6];
        public GoLabel Caption, WaveTag;

        // P2: the heights t of the combs' dots (F₂(t)'s degree-1 comb is also where its bars go); the comma's two dots
        public readonly double[][] CombT = new double[4][], FfT = new double[3][];
        public int CommaK, CommaJ;
        public float CommaY;
        public readonly GoLabel[] TTicks = new GoLabel[6], Titles = new GoLabel[4], FfDeg = new GoLabel[3];
        public GoLabel ImS, MeetTag, CommaTag, FfTitle;

        // P3: the prime powers up to 40, ascending, with their places, whether each is lit and its flare's age (−1: none)
        public int[] MarkN;
        public double[] MarkU;
        public bool[] MarkPrime, MarkIn;
        public float[] MarkFlare;
        public GoLabel[] MarkTags;
        public readonly double[] TickU = new double[6];
        public readonly GoLabel[] UTicks = new GoLabel[6];
        public GoLabel Readout, Phi, TTag;
        public float BoxTop;
        public int ReadCount = -1, ReadT = -1;

        // the line width for the zoom, and what each mesh was last built for
        public float W;
        public ulong SigLoops = ulong.MaxValue, SigBeads = ulong.MaxValue, SigWaves = ulong.MaxValue, SigTAxis = ulong.MaxValue;
        public ulong SigCombs = ulong.MaxValue, SigMeet = ulong.MaxValue, SigComma = ulong.MaxValue, SigFf = ulong.MaxValue;
        public ulong SigUAxis = ulong.MaxValue, SigMarks = ulong.MaxValue, SigWindow = ulong.MaxValue;

        // the state as drawn, for the callouts
        public float Flow, T = 12f;
        public int Tq = 120;
    }

    GoScene goScene;

    // ---- set-up -------------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:orbits: build the three pictures (all hidden until their parameters rise) and start the frame loop.</summary>
    void GrhOrbitsInit()
    {
        ClearTweens("go.");
        // a second set-up replaces the first: its groups go, with the meshes of its LiveMeshes, and its loop stops on seeing a
        // new scene
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (!g.name.StartsWith(GoGroup, StringComparison.Ordinal)) continue;
            foreach (MeshFilter mf in g.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null && mf.GetComponent<TMP_Text>() == null) Destroy(mf.sharedMesh);
            Destroy(g.gameObject);
        }

        GoScene s = new() { O = GrhOrbitsOrigin };
        goScene = s;
        s.Root = ExpGroup(GoGroup).transform;
        GoBuildLoops(s);
        GoBuildCombs(s);
        GoBuildWindow(s);
        StartCoroutine(GoWorldLoop(s));
    }

    void GoBuildLoops(GoScene s)
    {
        Vector3 o = s.O;
        float total = GoLoopGap * (GoLoopP.Length - 1), rMax = 0f;
        for (int i = 0; i < GoLoopP.Length; i++)
        {
            double lp = Math.Log(GoLoopP[i]);
            s.LoopLog[i] = (float)lp;
            s.LoopR[i] = (float)(GoLoopUnits * lp / (2.0 * Math.PI));
            total += 2f * s.LoopR[i];
            rMax = Mathf.Max(rMax, s.LoopR[i]);
        }

        // one row in a wide frame; in a tall one (SacksSpiral.Tall, set before a chapter's setup runs) two rows of three,
        // 2, 3, 5 above 7, 11, 13, so the loops fill a 9:16 frame instead of a thin strip across it
        int perRow = Tall ? 3 : GoLoopP.Length;
        float[] rowY = Tall ? new[] { 12f, -8f } : new[] { 0f };
        for (int row = 0, i0 = 0; i0 < GoLoopP.Length; row++, i0 += perRow)
        {
            int i1 = Mathf.Min(GoLoopP.Length, i0 + perRow);
            float width = GoLoopGap * (i1 - i0 - 1);
            for (int i = i0; i < i1; i++) width += 2f * s.LoopR[i];
            float x = -width * .5f;
            for (int i = i0; i < i1; i++)
            {
                s.LoopX[i] = x + s.LoopR[i];
                s.LoopY[i] = rowY[Mathf.Min(row, rowY.Length - 1)];
                x += 2f * s.LoopR[i] + GoLoopGap;
            }
        }

        s.LoopsG = ExpGroup(GoGroup + " loops").transform;
        s.Loops = new LiveMesh(s.LoopsG, "loops", Factory.GlowIntensity, -9);
        s.BeadsG = ExpGroup(GoGroup + " beads").transform;
        s.Beads = new LiveMesh(s.BeadsG, "beads", Factory.GlowIntensity, -7);
        s.WavesG = ExpGroup(GoGroup + " waves").transform;
        s.Waves = new LiveMesh(s.WavesG, "waves", Factory.SoftGlowIntensity, -8);

        // in one row under the loops: p (its top clear of the largest loop's tick and flash), its length, then the caption
        float capY = 0f;
        for (int i = 0; i < GoLoopP.Length; i++)
        {
            // the labels of a row sit under its largest loop
            float rRow = 0f;
            for (int j = 0; j < GoLoopP.Length; j++) if (s.LoopY[j] == s.LoopY[i]) rRow = Mathf.Max(rRow, s.LoopR[j]);
            float pTop = s.LoopY[i] - (rRow + 1.15f), pY = pTop - GoHalf(GoPSize);
            float lenTop = pY - GoHalf(GoPSize) - .3f, lenY = lenTop - GoLines(GoLenSize, 2) * .5f;
            capY = Mathf.Min(capY, lenTop - GoLines(GoLenSize, 2) - .8f - GoHalf(GoCapSize));
            string p = GoInt(GoLoopP[i]);
            s.PTags[i] = GoTag(s.LoopsG, p, o + new Vector3(s.LoopX[i], pY, -.1f), GoPSize, GrhGold);
            // two lines, so that the labels of the small loops on the left (8 apart) keep clear of each other
            s.LenTags[i] = GoTag(s.LoopsG, "length log " + p + "\n= " + GoF2(Math.Log(GoLoopP[i])), o + new Vector3(s.LoopX[i], lenY, -.1f),
                GoLenSize, GoWhite);
        }

        s.Caption = GoTag(s.BeadsG, "one flow, x → e<sup><size=150%>u</size></sup>x:  each prime a loop of length log p", o + new Vector3(0f, capY, -.1f),
            GoCapSize, GoWhite);

        // over the loop of 3, its lower edge clear of the top of the loop of 5 (the label's second line reaches over it)
        int w = GoWaveLoop;
        string p3 = GoInt(GoLoopP[w]);
        float waveY = (Tall ? s.LoopY[w] + s.LoopR[w] + 1.2f : s.LoopR[w + 1] + .6f) + GoLines(GoWaveSize, 2) * .5f;
        s.WaveTag = GoTag(s.WavesG, "waves on the loop of " + p3 + ":\nfrequencies 2πm / log " + p3 + " = " +
            GoF2(2.0 * Math.PI / Math.Log(GoLoopP[w])) + " m", o + new Vector3(s.LoopX[w], waveY, -.1f), GoWaveSize, GrhCyan);
    }

    void GoBuildCombs(GoScene s)
    {
        Vector3 o = s.O;
        s.TAxisG = ExpGroup(GoGroup + " t-axis").transform;
        s.TAxis = new LiveMesh(s.TAxisG, "axis", Factory.NoGlow, -12);
        s.CombsG = ExpGroup(GoGroup + " combs").transform;
        s.Combs = new LiveMesh(s.CombsG, "combs", Factory.SoftGlowIntensity, -8);
        s.MeetG = ExpGroup(GoGroup + " meet").transform;
        s.Meet = new LiveMesh(s.MeetG, "meet", Factory.GlowIntensity, -9);
        s.CommaG = ExpGroup(GoGroup + " comma").transform;
        s.Comma = new LiveMesh(s.CommaG, "comma", Factory.SoftGlowIntensity, -10);
        s.FfG = ExpGroup(GoGroup + " ff").transform;
        s.Ff = new LiveMesh(s.FfG, "function field", Factory.SoftGlowIntensity, -8);

        // the poles of (1 − p^−s)^−1 on the imaginary axis, t = 2πk/log p; a place of degree d of F₂(t) has norm 2^d
        for (int c = 0; c < GoCombP.Length; c++) s.CombT[c] = GoComb(2.0 * Math.PI / Math.Log(GoCombP[c]));
        for (int d = 1; d <= 3; d++) s.FfT[d - 1] = GoComb(2.0 * Math.PI / (d * Math.Log(2)));

        // the closest approach of the combs of 2 and 3 (k, j ≥ 1): 2πk/log 2 ≈ 2πj/log 3, i.e. 3^k ≈ 2^j
        double best = double.MaxValue;
        for (int k = 1; k < s.CombT[0].Length; k++)
        for (int j = 1; j < s.CombT[1].Length; j++)
        {
            double gap = Math.Abs(s.CombT[0][k] - s.CombT[1][j]);
            if (gap >= best) continue;
            best = gap;
            s.CommaK = k;
            s.CommaJ = j;
        }

        s.CommaY = GoT0Y + GoTScale * (float)(.5 * (s.CombT[0][s.CommaK] + s.CombT[1][s.CommaJ]));

        float top = GoT0Y + GoTScale * GoTMax, bottom = GoT0Y + GoTScale * GoTMin;
        for (int k = 0; k < s.TTicks.Length; k++)
            s.TTicks[k] = GoTag(s.TAxisG, GoInt(k * (int)GoTTick), o + new Vector3(GoAxisX - 1.3f, GoT0Y + GoTScale * k * GoTTick, -.1f),
                GoTickSize, GrhAxis, TextAlignmentOptions.Right);
        s.ImS = GoTag(s.TAxisG, "Im s", o + new Vector3(GoAxisX, top + .8f + GoHalf(GoTickSize), -.1f), GoTickSize, GrhAxis);
        for (int c = 0; c < GoCombP.Length; c++)
            s.Titles[c] = GoTag(s.CombsG, GoInt(GoCombP[c]), o + new Vector3(GoCombX[c], top + .8f + GoHalf(GoTitleSize), -.1f), GoTitleSize,
                GrhGold);

        // the notes right of the columns, centred on their heights (two and three lines, so that they end before the panel)
        s.MeetTag = GoTag(s.MeetG, "they meet\nonly at 0", o + new Vector3(GoNoteX, GoT0Y, -.1f), GoMeetSize, Color.white,
            TextAlignmentOptions.Left);
        s.CommaTag = GoTag(s.CommaG, "2<sup>" + GoInt(s.CommaJ) + "</sup> ≈ 3<sup>" + GoInt(s.CommaK) + "</sup>:\nthe Pythagorean comma —\nclose, never equal",
            o + new Vector3(GoNoteX, s.CommaY, -.1f), GoCommaSize, GoNoteRed, TextAlignmentOptions.Left);

        // F₂(t)'s title above its panel (above the comma's note too), centred on it unless that would run past GoFfRight
        string title = "F<sub>2</sub>(t):  every comb repeats  —\nstrips become annuli";
        float half = GoWidthEm(title) * GoFfSize * LabelBoost * .05f;
        float tx = Mathf.Min(.5f * (GoFfX0 + GoFfX1), GoFfRight - half);
        s.FfTitle = GoTag(s.FfG, title, o + new Vector3(tx, top + 1.3f + GoLines(GoFfSize, 2) * .5f, -.1f), GoFfSize, GrhCyan);
        for (int d = 0; d < 3; d++)
            s.FfDeg[d] = GoTag(s.FfG, "deg " + GoInt(d + 1), o + new Vector3(GoFfX[d], bottom - .6f - GoHalf(GoDegSize), -.1f), GoDegSize,
                GrhCyan);
    }

    void GoBuildWindow(GoScene s)
    {
        Vector3 o = s.O;
        s.UAxisG = ExpGroup(GoGroup + " u-axis").transform;
        s.UAxis = new LiveMesh(s.UAxisG, "axis", Factory.NoGlow, -12);
        s.MarksG = ExpGroup(GoGroup + " marks").transform;
        s.Marks = new LiveMesh(s.MarksG, "marks", Factory.SoftGlowIntensity, -8);
        s.WindowG = ExpGroup(GoGroup + " window").transform;
        s.Window = new LiveMesh(s.WindowG, "window", Factory.SoftGlowIntensity, -11);

        // the ticks and their labels under the axis (clear of a lit mark's ring)
        float tickY = GoWinY - 1.2f - GoHalf(GoTickSize);
        for (int k = 0; k < GoWinTicks.Length; k++)
        {
            s.TickU[k] = Math.Log(GoWinTicks[k]);
            string t = k == 0 ? "x = 1" : GoInt(GoWinTicks[k]);
            s.UTicks[k] = GoTag(s.UAxisG, t, GoAtU(s, s.TickU[k], tickY - GoWinY), GoTickSize, GrhAxis);
        }

        // the prime powers up to 40, each with its number above it: in the first row free of the label before it, so the
        // crowded ones (16, 17; 29, 31, 32) alternate between two rows
        ExpEnsureSieve(GoWinMax + 1);
        List<int> pn = new();
        for (int n = 2; n <= GoWinMax; n++)
            if (GoPrimePower(n))
                pn.Add(n);
        int count = pn.Count;
        s.MarkN = pn.ToArray();
        s.MarkU = new double[count];
        s.MarkPrime = new bool[count];
        s.MarkIn = new bool[count];
        s.MarkFlare = new float[count];
        s.MarkTags = new GoLabel[count];
        float rowH = 2f * GoHalf(GoMarkSize) + GoRowGap;
        float[] rowEnd = { float.MinValue, float.MinValue, float.MinValue };
        int[] row = new int[count];
        int rows = 1;
        for (int i = 0; i < count; i++)
        {
            s.MarkU[i] = Math.Log(s.MarkN[i]);
            s.MarkPrime[i] = ExpPrime(s.MarkN[i]);
            s.MarkFlare[i] = -1f;
            float x = GoWinX0 + GoWinUnits * (float)s.MarkU[i];
            float half = GoWidthEm(GoInt(s.MarkN[i])) * GoMarkSize * LabelBoost * .05f;
            int r = 0;
            while (r < 2 && x - half < rowEnd[r] + .3f) r++;
            rowEnd[r] = x + half;
            row[i] = r;
            rows = Mathf.Max(rows, r + 1);
        }

        for (int i = 0; i < count; i++)
        {
            float y = GoMarkRowsAt + GoHalf(GoMarkSize) + row[i] * rowH;
            s.MarkTags[i] = GoTag(s.MarksG, GoInt(s.MarkN[i]), GoAtU(s, s.MarkU[i], y), GoMarkSize, s.MarkPrime[i] ? GrhGold : GoOrange);
        }

        // the window's box covers the marks and their numbers; the bump stands on its top
        s.BoxTop = GoWinY + GoMarkRowsAt + rows * rowH - GoRowGap + .3f;
        s.Readout = GoTag(s.WindowG, "", o + new Vector3(.5f * (2f * GoWinX0 + GoWinUnits * (float)Math.Log(GoWinMax)),
            tickY - GoHalf(GoTickSize) - .6f, -.1f), GoReadSize, GoWhite, TextAlignmentOptions.Top);
        s.Phi = GoTag(s.WindowG, "φ", o, GoPhiSize, GrhCyan);
        s.TTag = GoTag(s.WindowG, "T", o, GoTSize, GrhCyan, TextAlignmentOptions.Left);
    }

    // ---- the frame loop -----------------------------------------------------------------------------------------------------

    IEnumerator GoWorldLoop(GoScene s)
    {
        while (s == goScene && s.Root != null)
        {
            GoUpdate(s);
            yield return null;
        }
    }

    void GoUpdate(GoScene s)
    {
        // every parameter, every frame (a key first read late would jump on its first tween instead of easing)
        float loops = Tw("go.loops", 0f), flow = Tw("go.flow", 0f), modes = Tw("go.modes", 0f);
        float comb = Tw("go.comb", 0f), comma = Tw("go.comma", 0f), ff = Tw("go.ff", 0f);
        float window = Tw("go.window", 0f), tw = Tw("go.T", 12f);
        loops = Mathf.Clamp01(loops);
        modes = Mathf.Clamp01(modes);
        comb = Mathf.Clamp01(comb);
        comma = Mathf.Clamp01(comma);
        ff = Mathf.Clamp01(ff);
        window = Mathf.Clamp01(window);
        if (float.IsNaN(flow) || float.IsInfinity(flow)) flow = 0f;
        float T = float.IsNaN(tw) ? 12f : Mathf.Clamp(tw, 1f, GoWinMax);
        s.Flow = flow;
        s.T = T;
        s.Tq = Mathf.RoundToInt(T * 10f);

        GoZoom(s);
        // each piece only while its group stands (exp:clearchild may take one away)
        if (s.LoopsG != null) GoLoopsFrame(s, loops);
        if (s.BeadsG != null) GoBeadsFrame(s, loops, flow);
        if (s.WavesG != null) GoWavesFrame(s, modes);
        if (s.TAxisG != null) GoTAxisFrame(s, comb);
        if (s.CombsG != null) GoCombsFrame(s, comb);
        if (s.MeetG != null) GoMeetFrame(s, comb);
        if (s.CommaG != null) GoCommaFrame(s, comma, ff);
        if (s.FfG != null) GoFfFrame(s, ff);
        if (s.UAxisG != null) GoUAxisFrame(s, window);
        if (s.MarksG != null) GoMarksFrame(s, window);
        if (s.WindowG != null) GoWindowFrame(s, window);
    }

    /// <summary>
    /// Line widths follow the zoom a little (as SqUpdate's): from the camera's distance to where it looks on the page, or to
    /// the nearest picture's middle; changed only when that moves by more than 6 %, so the camera's drift does not rebuild the
    /// meshes every frame.
    /// </summary>
    void GoZoom(GoScene s)
    {
        Camera cam = Camera.main;
        Vector3 o = s.O;
        float dist = float.MaxValue;
        if (cam != null)
        {
            Vector3 cp = cam.transform.position, fwd = cam.transform.forward;
            foreach (Vector3 f in GoFocus) dist = Mathf.Min(dist, Vector3.Distance(cp, o + f));
            if (fwd.z > .2f)
            {
                float along = (o.z - cp.z) / fwd.z;
                Vector3 hit = cp + fwd * along;
                if (along > 0f && Mathf.Abs(hit.x - o.x) < 120f && hit.y > o.y - 90f && hit.y < o.y + 130f) dist = Mathf.Min(dist, along);
            }
        }

        if (dist > 900f)
        {
            // looking at another world (or no camera): keep the widths
            if (s.W <= 0f) s.W = .15f;
            return;
        }

        float w = Mathf.Clamp(dist * .0019f, .02f, 2f);
        if (s.W <= 0f || Mathf.Abs(w / s.W - 1f) > .06f) s.W = w;
    }

    // ---- P1: the loops ------------------------------------------------------------------------------------------------------

    void GoLoopsFrame(GoScene s, float loops)
    {
        float trace = GoS(0f, .7f, loops), tick = GoS(0f, .15f, loops), tags = GoS(.45f, 1f, loops);
        for (int i = 0; i < GoLoopP.Length; i++)
        {
            s.PTags[i].Show(tags);
            s.LenTags[i].Show(tags);
        }

        if (!GoOn(s.Loops, tick > .002f)) return;
        ulong sig = GoSig(GoSig(GoSig(GoSig0, trace, 4096f), tick, 1024f), s.W, 4000f);
        if (sig == s.SigLoops) return;
        s.SigLoops = sig;
        LiveMesh m = s.Loops;
        m.Begin();
        Color white = GoA(Color.white, .9f * tick);
        int n = Mathf.CeilToInt(GoLoopSteps * trace);
        float span = 2f * Mathf.PI * trace;
        for (int i = 0; i < GoLoopP.Length; i++)
        {
            Vector3 c = s.O + new Vector3(s.LoopX[i], s.LoopY[i], 0f);
            float r = s.LoopR[i];
            // traced counter-clockwise from the base point, as the flow runs
            Vector3 prev = GoOnLoop(c, r, 0f);
            for (int j = 1; j <= n; j++)
            {
                Vector3 p = GoOnLoop(c, r, span * j / n);
                m.Seg(prev, p, GrhGold, s.W * 1.5f);
                prev = p;
            }

            m.Seg(c + new Vector3(0f, -r + GoTickHalf, 0f), c + new Vector3(0f, -r - GoTickHalf, 0f), white, s.W * .9f);
        }

        m.End();
    }

    void GoBeadsFrame(GoScene s, float loops, float flow)
    {
        float vis = GoS(0f, .15f, loops);
        s.Caption.Show(GoS(0f, .3f, Mathf.Abs(flow)) * vis);
        if (!GoOn(s.Beads, vis > .002f)) return;
        ulong sig = GoSig(GoSig(GoSig(GoSig0, vis, 1024f), flow, 1e4f), s.W, 4000f);
        if (sig == s.SigBeads) return;
        s.SigBeads = sig;
        LiveMesh m = s.Beads;
        m.Begin();
        for (int i = 0; i < GoLoopP.Length; i++)
        {
            Vector3 c = s.O + new Vector3(s.LoopX[i], s.LoopY[i], 0f);
            float r = s.LoopR[i], fl = GoFlash(flow, s.LoopLog[i]);
            if (fl > .002f)
            {
                // the base tick flashes as the bead passes it: longer, wider and white, inside a ring that spreads as it fades
                Vector3 b = c + new Vector3(0f, -r, 0f), half = new(0f, GoTickHalf + .3f * fl, 0f);
                m.Seg(b + half, b - half, GoA(Color.white, fl * vis), s.W * (1f + 1.2f * fl));
                GoRing(m, b, .45f + .45f * (1f - fl), GoA(Color.white, .9f * fl * vis), s.W * .9f);
            }

            GoDisc(m, GoBeadAt(c, r, flow, s.LoopLog[i]), GoBeadR, GoA(Color.white, vis));
        }

        m.End();
    }

    void GoWavesFrame(GoScene s, float modes)
    {
        s.WaveTag.Show(GoS(0f, .12f, modes));
        if (!GoOn(s.Waves, modes > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig0, modes, 4096f), s.W, 4000f);
        if (sig == s.SigWaves) return;
        s.SigWaves = sig;
        LiveMesh m = s.Waves;
        m.Begin();
        Vector3 c = s.O + new Vector3(s.LoopX[GoWaveLoop], s.LoopY[GoWaveLoop], 0f);
        float r = s.LoopR[GoWaveLoop];
        for (int mode = 1; mode <= 3; mode++)
        {
            // mode m is drawn round the loop as go.modes runs from (m − 1)/3 to m/3, and fades to 40 % while the next is drawn
            float drawn = Mathf.Clamp01(3f * modes - (mode - 1));
            if (drawn <= 0f) break;
            float next = mode < 3 ? Mathf.Clamp01(3f * modes - mode) : 0f;
            Color col = GoA(GrhCyan, 1f - .6f * next);
            int n = Mathf.Max(1, Mathf.CeilToInt(GoWaveSteps * drawn));
            float span = 2f * Mathf.PI * drawn;
            Vector3 prev = GoOnLoop(c, r + GoWaveAmp, 0f);
            for (int j = 1; j <= n; j++)
            {
                float th = span * j / n;
                Vector3 p = GoOnLoop(c, r + GoWaveAmp * Mathf.Cos(mode * th), th);
                m.Seg(prev, p, col, s.W);
                prev = p;
            }
        }

        m.End();
    }

    // ---- P2: the combs ------------------------------------------------------------------------------------------------------

    void GoTAxisFrame(GoScene s, float comb)
    {
        float g = GoS(0f, .7f, comb), front = GoTMin + (GoTMax - GoTMin) * g;
        for (int k = 0; k < s.TTicks.Length; k++) s.TTicks[k].Show(g > 0f ? Mathf.Clamp01((front - k * GoTTick) / 6f) : 0f);
        s.ImS.Show(GoS(0f, .2f, comb));
        if (!GoOn(s.TAxis, g > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig0, g, 4096f), s.W, 4000f);
        if (sig == s.SigTAxis) return;
        s.SigTAxis = sig;
        LiveMesh m = s.TAxis;
        m.Begin();
        Color grey = GoA(GrhAxis, .85f);
        m.Seg(GoAtT(s, GoAxisX, GoTMin), GoAtT(s, GoAxisX, front), grey, s.W * .7f);
        for (int k = 0; k < s.TTicks.Length; k++)
        {
            float t = k * GoTTick, a = Mathf.Clamp01((front - t) / 6f);
            if (a <= 0f) break;
            m.Seg(GoAtT(s, GoAxisX, t), GoAtT(s, GoAxisX - .9f, t), GoA(GrhAxis, .85f * a), s.W * .7f);
        }

        m.End();
    }

    void GoCombsFrame(GoScene s, float comb)
    {
        float g = GoS(0f, .7f, comb), front = GoTMin + (GoTMax - GoTMin) * g, titles = GoS(0f, .2f, comb);
        for (int c = 0; c < GoCombP.Length; c++) s.Titles[c].Show(titles);
        if (!GoOn(s.Combs, g > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig0, g, 4096f), s.W, 4000f);
        if (sig == s.SigCombs) return;
        s.SigCombs = sig;
        LiveMesh m = s.Combs;
        m.Begin();
        // the thin grey columns first, then the dots on them, each popping in as the growth passes it
        for (int c = 0; c < GoCombP.Length; c++) m.Seg(GoAtT(s, GoCombX[c], GoTMin), GoAtT(s, GoCombX[c], front), GoA(GrhAxis, .6f), s.W * .55f);
        for (int c = 0; c < GoCombP.Length; c++) GoDots(s, m, GoCombX[c], s.CombT[c], front, GrhGold);
        m.End();
    }

    void GoMeetFrame(GoScene s, float comb)
    {
        float bar = GoS(.7f, .9f, comb);
        s.MeetTag.Show(GoS(.8f, 1f, comb));
        if (!GoOn(s.Meet, bar > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig0, bar, 4096f), s.W, 4000f);
        if (sig == s.SigMeet) return;
        s.SigMeet = sig;
        LiveMesh m = s.Meet;
        m.Begin();
        float x0 = GoCombX[0], x1 = GoCombX[GoCombP.Length - 1];
        m.Seg(GoAtT(s, x0, 0), GoAtT(s, x0 + (x1 - x0) * bar, 0), Color.white, s.W * 1.3f);
        m.End();
    }

    void GoCommaFrame(GoScene s, float comma, float ff)
    {
        // the note gives way to F₂(t)'s panel, which comes in where it stands
        s.CommaTag.Show(GoS(.3f, 1f, comma) * (1f - GoS(0f, .3f, ff)));
        if (!GoOn(s.Comma, comma > .002f)) return;
        ulong sig = GoSig(GoSig(GoSig0, comma, 1024f), s.W, 4000f);
        if (sig == s.SigComma) return;
        s.SigComma = sig;
        LiveMesh m = s.Comma;
        m.Begin();
        Vector3 o = s.O;
        float x0 = GoCombX[0] - 1.6f, x1 = GoCombX[1] + 1.6f, y = s.CommaY;
        Vector3 a = o + new Vector3(x0, y - GoBandHalf, 0f), b = o + new Vector3(x1, y - GoBandHalf, 0f);
        Vector3 c = o + new Vector3(x1, y + GoBandHalf, 0f), d = o + new Vector3(x0, y + GoBandHalf, 0f);
        m.Quad(a, b, c, d, GoA(GrhRed, .24f * comma));
        m.Seg(a, b, GoA(GrhRed, .45f * comma), s.W * .6f);
        m.Seg(d, c, GoA(GrhRed, .45f * comma), s.W * .6f);
        GoRing(m, GoAtT(s, GoCombX[0], s.CombT[0][s.CommaK]), GoRingR, GoA(GrhRed, comma), s.W * 1.1f);
        GoRing(m, GoAtT(s, GoCombX[1], s.CombT[1][s.CommaJ]), GoRingR, GoA(GrhRed, comma), s.W * 1.1f);
        m.End();
    }

    void GoFfFrame(GoScene s, float ff)
    {
        float g = GoS(0f, .6f, ff), front = GoTMin + (GoTMax - GoTMin) * g, bars = GoS(.5f, .85f, ff), tags = GoS(0f, .3f, ff);
        s.FfTitle.Show(tags);
        for (int d = 0; d < 3; d++) s.FfDeg[d].Show(tags);
        if (!GoOn(s.Ff, g > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig(GoSig0, g, 4096f), bars, 1024f), s.W, 4000f);
        if (sig == s.SigFf) return;
        s.SigFf = sig;
        LiveMesh m = s.Ff;
        m.Begin();
        for (int d = 0; d < 3; d++) m.Seg(GoAtT(s, GoFfX[d], GoTMin), GoAtT(s, GoFfX[d], front), GoA(GrhAxis, .6f), s.W * .55f);
        // all three combs contain the multiples of 2π/log 2 (the degree-1 comb): a bar across the panel at each
        if (bars > .002f)
            foreach (double t in s.FfT[0])
            {
                float a = bars * Mathf.Clamp01((front - (float)t) / 5f);
                if (a <= .002f) break;
                m.Seg(GoAtT(s, GoFfX0, t), GoAtT(s, GoFfX1, t), GoA(GrhCyan, .85f * a), s.W * 1.1f);
            }

        for (int d = 0; d < 3; d++) GoDots(s, m, GoFfX[d], s.FfT[d], front, GrhCyan);
        m.End();
    }

    // ---- P3: the window -----------------------------------------------------------------------------------------------------

    void GoUAxisFrame(GoScene s, float window)
    {
        float a = GoS(0f, .35f, window), front = (float)Math.Log(GoWinMax) * a;
        for (int k = 0; k < s.UTicks.Length; k++) s.UTicks[k].Show(a > 0f ? Mathf.Clamp01((front - (float)s.TickU[k]) / .15f) : 0f);
        if (!GoOn(s.UAxis, a > .0005f)) return;
        ulong sig = GoSig(GoSig(GoSig0, a, 4096f), s.W, 4000f);
        if (sig == s.SigUAxis) return;
        s.SigUAxis = sig;
        LiveMesh m = s.UAxis;
        m.Begin();
        Color grey = GoA(GrhAxis, .85f);
        m.Seg(GoAtU(s, 0, 0f), GoAtU(s, front, 0f), grey, s.W * .7f);
        for (int k = 0; k < s.TickU.Length; k++)
            if (s.TickU[k] <= front)
                m.Seg(GoAtU(s, s.TickU[k], 0f), GoAtU(s, s.TickU[k], -.7f), grey, s.W * .7f);
        m.End();
    }

    void GoMarksFrame(GoScene s, float window)
    {
        float front = (float)Math.Log(GoWinMax) * GoS(.1f, .55f, window), wv = GoS(.55f, 1f, window);
        ulong sig = GoSig(GoSig(GoSig(GoSig(GoSig0, front, 4096f), wv, 1024f), s.Tq, 1f), s.W, 4000f);
        bool any = false;
        for (int i = 0; i < s.MarkN.Length; i++)
        {
            // below T (to the tenth the readout shows) and in place: lit, flaring once as it comes in
            float appear = Mathf.Clamp01((front - (float)s.MarkU[i]) / .25f);
            bool inside = 10 * s.MarkN[i] < s.Tq, lit = inside && wv > .5f && appear >= 1f;
            if (lit && !s.MarkIn[i]) s.MarkFlare[i] = 0f;
            s.MarkIn[i] = lit;
            if (s.MarkFlare[i] >= 0f)
            {
                s.MarkFlare[i] += Time.deltaTime;
                if (s.MarkFlare[i] >= GoFlareSeconds) s.MarkFlare[i] = -1f;
                else sig = GoSig(GoSig(sig, i, 1f), s.MarkFlare[i], 240f);
            }

            s.MarkTags[i].Show(appear * (inside ? 1f : Mathf.Lerp(1f, .25f, wv)));
            any |= appear > 0f;
        }

        if (!GoOn(s.Marks, any)) return;
        if (sig == s.SigMarks) return;
        s.SigMarks = sig;
        LiveMesh m = s.Marks;
        m.Begin();
        for (int i = 0; i < s.MarkN.Length; i++)
        {
            float appear = Mathf.Clamp01((front - (float)s.MarkU[i]) / .25f);
            bool inside = 10 * s.MarkN[i] < s.Tq;
            float alpha = appear * (inside ? 1f : Mathf.Lerp(1f, .25f, wv));
            if (alpha <= .002f) continue;
            float fl = s.MarkFlare[i] >= 0f ? 1f - s.MarkFlare[i] / GoFlareSeconds : 0f;
            Color baseCol = s.MarkPrime[i] ? GrhGold : GoOrange;
            Vector3 p = GoAtU(s, s.MarkU[i], 0f);
            if (inside && wv > .002f)
                GoRing(m, p, .62f + .2f * fl, GoA(Color.white, (.7f + .3f * fl) * wv * appear), s.W * (1f + 1.4f * fl));
            float r = (s.MarkPrime[i] ? .42f : .34f) * (.4f + .6f * appear) * (1f + .3f * fl);
            GoDisc(m, p, r, GoA(inside ? Color.Lerp(baseCol, Color.white, .25f * wv) : baseCol, alpha));
        }

        m.End();
    }

    void GoWindowFrame(GoScene s, float window)
    {
        float wv = GoS(.55f, 1f, window);
        double lt = Math.Log(s.T);
        bool open = lt > .005;
        float xT = GoWinX0 + GoWinUnits * (float)lt;
        s.Readout.Show(wv);
        s.Phi.Show(open ? wv : 0f);
        s.TTag.Show(open ? wv : 0f);

        // the readout: the prime powers below T, written again only when they or T's tenth change
        int count = 0;
        while (count < s.MarkN.Length && 10 * s.MarkN[count] < s.Tq) count++;
        if (count != s.ReadCount || s.Tq != s.ReadT)
        {
            s.ReadCount = count;
            s.ReadT = s.Tq;
            s.Readout.Box.TextField.text = GoReadout(s, count, s.Tq);
        }

        s.Phi.Move(s.O + new Vector3(GoWinX0 + GoWinUnits * (float)(.5 * lt), s.BoxTop + GoBumpH + .5f + GoHalf(GoPhiSize), -.1f));
        s.TTag.Move(s.O + new Vector3(xT + .3f, s.BoxTop + .35f + GoHalf(GoTSize), -.1f));

        if (!GoOn(s.Window, wv > .002f && open)) return;
        ulong sig = GoSig(GoSig(GoSig(GoSig0, wv, 1024f), (float)lt, 1e5f), s.W, 4000f);
        if (sig == s.SigWindow) return;
        s.SigWindow = sig;
        LiveMesh m = s.Window;
        m.Begin();
        Vector3 o = s.O;
        Vector3 a = GoAtU(s, 0, -GoBoxDrop), b = GoAtU(s, lt, -GoBoxDrop);
        Vector3 tl = o + new Vector3(GoWinX0, s.BoxTop, 0f), tr = o + new Vector3(xT, s.BoxTop, 0f);
        Color bright = GoA(Color.Lerp(GrhCyan, Color.white, .3f), wv), fill = GoA(GrhCyan, .1f * wv);
        // the box over (1, T) (no side edges: the right one would cross the numbers of the marks next to T), the support lit
        // along the axis, and the bump's baseline on the box's top
        m.Quad(a, b, tr, tl, GoA(GrhCyan, .12f * wv));
        m.Seg(GoAtU(s, 0, 0f), GoAtU(s, lt, 0f), GoA(GrhCyan, .9f * wv), s.W * 1.2f);
        m.Seg(tl, tr, GoA(GrhCyan, .5f * wv), s.W * .6f);
        // φ(u) = sin²(πu / log T), 6 units tall: a faint fill under a bright line
        Vector3 prev = tl;
        for (int j = 1; j <= GoBumpSteps; j++)
        {
            float f = (float)j / GoBumpSteps, h = Mathf.Sin(Mathf.PI * f);
            Vector3 foot = o + new Vector3(GoWinX0 + (xT - GoWinX0) * f, s.BoxTop, 0f), p = foot + new Vector3(0f, GoBumpH * h * h, 0f);
            m.Quad(new Vector3(prev.x, s.O.y + s.BoxTop, prev.z), foot, p, prev, fill);
            m.Seg(prev, p, bright, s.W * 1.3f);
            prev = p;
        }

        m.End();
    }

    /// <summary>"φ lives on (1, T), T = 12:  only 2, 3, …, 11 can register  —" and the phrase (the list on its own line if long).</summary>
    static string GoReadout(GoScene s, int count, int tq)
    {
        string head = "φ lives on (1, T), T = " + GoTenth(tq) + ":";
        if (count == 0) return head + "  no prime power below T  —\nevery prime's loop gives 0";
        StringBuilder b = new("only ");
        for (int i = 0; i < count; i++)
        {
            if (i > 0) b.Append(", ");
            b.Append(GoInt(s.MarkN[i]));
        }

        b.Append(" can register  —");
        string list = b.ToString(), one = head + "  " + list;
        bool fits = GoWidthEm(one) * GoReadSize * LabelBoost * .1f <= GoReadoutW;
        return (fits ? one : head + "\n" + list) + "\nevery larger prime's loop gives 0";
    }

    // ---- callouts and verbs -------------------------------------------------------------------------------------------------

    /// <summary>
    /// A point of the orbits world for a callout (exp:callgrh:orbits/PART), as drawn now and lifted a little toward the camera:
    /// loop:P the top of loop P · bead:P its bead · base:P its base point · comb:P:K dot K of P's comb (0 by default) · comma
    /// the middle of the comma's band · ff[:M] the middle of F₂(t)'s bar M (1 by default) · window the top of the bump · mark:N
    /// N's place on the window's axis (its mark if N is a prime power) · meet the middle of the bar at t = 0. The numbers may
    /// be separated by anything but digits ("loop=3", "comb/2/12"). Anything else, or a part before the world is set up: O.
    /// </summary>
    Vector3 GrhOrbitsPoint(string part)
    {
        GoScene s = goScene;
        Vector3 o = s != null ? s.O : GrhOrbitsOrigin, lift = Vector3.back * .1f;
        if (s == null || string.IsNullOrEmpty(part)) return o;
        string q = part.Trim().ToLowerInvariant();
        int i = 0;
        while (i < q.Length && char.IsLetter(q[i])) i++;
        string kind = q.Substring(0, i);
        int n1 = GoNextInt(q, ref i), n2 = GoNextInt(q, ref i);
        switch (kind)
        {
            case "loop":
            case "bead":
            case "base":
            {
                int k = Array.IndexOf(GoLoopP, n1);
                if (k < 0) return o;
                Vector3 c = o + new Vector3(s.LoopX[k], s.LoopY[k], 0f);
                float r = s.LoopR[k];
                return (kind == "loop" ? c + new Vector3(0f, r, 0f) : kind == "base" ? c - new Vector3(0f, r, 0f) : GoBeadAt(c, r, s.Flow, s.LoopLog[k])) + lift;
            }
            case "comb":
            {
                int c = Array.IndexOf(GoCombP, n1);
                if (c < 0) return o;
                double[] t = s.CombT[c];
                return GoAtT(s, GoCombX[c], t[Mathf.Clamp(n2 < 0 ? 0 : n2, 0, t.Length - 1)]) + lift;
            }
            case "comma":
                return o + new Vector3(.5f * (GoCombX[0] + GoCombX[1]), s.CommaY, 0f) + lift;
            case "ff":
            {
                double[] t = s.FfT[0];
                return GoAtT(s, .5f * (GoFfX0 + GoFfX1), t[Mathf.Clamp(n1 < 0 ? 1 : n1, 0, t.Length - 1)]) + lift;
            }
            case "window":
            {
                double lt = Math.Log(s.T);
                return o + new Vector3(GoWinX0 + GoWinUnits * (float)(.5 * lt), s.BoxTop + (lt > .005 ? GoBumpH : 0f), 0f) + lift;
            }
            case "mark":
                return n1 >= 1 && n1 <= GoWinMax ? GoAtU(s, Math.Log(n1), 0f) + lift : o;
            case "meet":
                return GoAtT(s, .5f * (GoCombX[0] + GoCombX[GoCombP.Length - 1]), 0) + lift;
            default:
                return o;
        }
    }

    /// <summary>The orbits world's own verb: exp:grh:orbitsflare:PART[:RADIUS[:SECONDS]] (a white flare at a callout part).</summary>
    bool GrhOrbitsCommand(string verb, string[] args)
    {
        if (verb != "orbitsflare") return false;
        string part = args != null && args.Length > 0 && args[0].Length > 0 ? args[0] : "window";
        float radius = args != null && args.Length > 1 && float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float rv) ? rv : 1.6f;
        float secs = args != null && args.Length > 2 && float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float sv) ? sv : 1.6f;
        Flare(GrhOrbitsPoint(part), radius, secs);
        return true;
    }

    // ---- helpers ------------------------------------------------------------------------------------------------------------

    /// <summary>The heights t = k·step for k = 0, 1, … up to GoTDots.</summary>
    static double[] GoComb(double step)
    {
        int n = (int)Math.Floor(GoTDots / step + 1e-9) + 1;
        double[] t = new double[n];
        for (int k = 0; k < n; k++) t[k] = k * step;
        return t;
    }

    /// <summary>A comb's dots at x, up to the growth's front: each grows in (and fades in) over 5 units of t once passed.</summary>
    static void GoDots(GoScene s, LiveMesh m, float x, double[] ts, float front, Color col)
    {
        foreach (double t in ts)
        {
            float a = Mathf.Clamp01((front - (float)t) / 5f);
            if (a <= .002f) break;
            GoDisc(m, GoAtT(s, x, t), GoDotR * (.4f + .6f * a), GoA(col, a));
        }
    }

    static bool GoPrimePower(int n)
    {
        int p = 2;
        while (n % p != 0) p++;
        while (n % p == 0) n /= p;
        return n == 1 && ExpPrime(p);
    }

    /// <summary>P2's point at x and height t.</summary>
    static Vector3 GoAtT(GoScene s, float x, double t) => s.O + new Vector3(x, GoT0Y + GoTScale * (float)t, 0f);

    /// <summary>P3's point at u = log x on the window's axis, dy above it.</summary>
    static Vector3 GoAtU(GoScene s, double u, float dy) => s.O + new Vector3(GoWinX0 + GoWinUnits * (float)u, GoWinY + dy, 0f);

    /// <summary>The point at angle θ round a loop, counter-clockwise from its base point (its bottom).</summary>
    static Vector3 GoOnLoop(Vector3 c, float r, float th) => c + new Vector3(r * Mathf.Sin(th), -r * Mathf.Cos(th), 0f);

    /// <summary>A loop's bead at flow time u: at angle 2π·(u mod log p)/log p from the base point.</summary>
    static Vector3 GoBeadAt(Vector3 c, float r, float u, float len)
    {
        double f = u / (double)len;
        f -= Math.Floor(f);
        return GoOnLoop(c, r, (float)(2.0 * Math.PI * f)) + Vector3.back * .05f;
    }

    /// <summary>The base tick's flash: 1 as the bead passes it (|u| = k·log p, k ≥ 1), fading to 0 over GoFlashSpan of u.</summary>
    static float GoFlash(float u, float len)
    {
        double a = Math.Abs((double)u), k = Math.Floor(a / len);
        return k < 1 ? 0f : Mathf.Clamp01(1f - (float)(a - k * len) / GoFlashSpan);
    }

    /// <summary>A flat disc in the page, as a fan of 16 triangles.</summary>
    static void GoDisc(LiveMesh m, Vector3 c, float r, Color col)
    {
        for (int i = 0; i < 16; i++)
        {
            Vector3 a = c + new Vector3(GoCircle16[i].x * r, GoCircle16[i].y * r, 0f), b = c + new Vector3(GoCircle16[i + 1].x * r, GoCircle16[i + 1].y * r, 0f);
            m.Quad(c, a, b, b, col);
        }
    }

    static void GoRing(LiveMesh m, Vector3 c, float r, Color col, float w)
    {
        Vector3 prev = c + new Vector3(GoCircle32[0].x * r, GoCircle32[0].y * r, 0f);
        for (int i = 1; i < GoCircle32.Length; i++)
        {
            Vector3 p = c + new Vector3(GoCircle32[i].x * r, GoCircle32[i].y * r, 0f);
            m.Seg(prev, p, col, w);
            prev = p;
        }
    }

    static Vector2[] GoUnit(int n)
    {
        Vector2[] c = new Vector2[n + 1];
        for (int i = 0; i <= n; i++)
        {
            float a = i % n * (2f * Mathf.PI / n);
            c[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
        }

        return c;
    }

    /// <summary>A renderer on while its piece shows (off, it keeps its last mesh, which is rebuilt when the piece next changes).</summary>
    static bool GoOn(LiveMesh m, bool on)
    {
        if (m.Renderer.enabled != on) m.Renderer.enabled = on;
        return on;
    }

    /// <summary>0 below a, 1 above b, smooth between.</summary>
    static float GoS(float a, float b, float x) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((x - a) / (b - a)));

    static Color GoA(Color c, float a) => new(c.r, c.g, c.b, a);

    const ulong GoSig0 = 14695981039346656037UL;

    /// <summary>A signature of quantised parameters (FNV-style), compared to decide whether a mesh needs rebuilding.</summary>
    static ulong GoSig(ulong h, float v, float quantum)
    {
        unchecked
        {
            return (h ^ (ulong)(long)Math.Round((double)v * quantum)) * 1099511628211UL;
        }
    }

    /// <summary>Half the height of a one-line label of this size (about .6 em, an em being size/10 units, × LabelBoost).</summary>
    static float GoHalf(float size) => .06f * size * LabelBoost;

    /// <summary>The height of n lines of a label of this size (1.2 em a line).</summary>
    static float GoLines(float size, int n) => .12f * size * LabelBoost * n;

    GoLabel GoTag(Transform g, string text, Vector3 pos, float size, Color col, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        TextBox t = ExpLabelWide(g, text, pos, size, col, align);
        Outline(t.TextField);
        return new GoLabel(t, pos);
    }

    static int GoNextInt(string q, ref int i)
    {
        while (i < q.Length && !char.IsDigit(q[i])) i++;
        if (i >= q.Length) return -1;
        int v = 0;
        while (i < q.Length && char.IsDigit(q[i]))
        {
            if (v < 100000) v = v * 10 + (q[i] - '0');
            i++;
        }

        return v;
    }

    static string GoInt(int v) => v.ToString(CultureInfo.InvariantCulture);

    static string GoF2(double v) => v.ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>T from its tenths: "12", or "12.5" between whole numbers.</summary>
    static string GoTenth(int tq) => tq % 10 == 0 ? GoInt(tq / 10) : (tq / 10.0).ToString("0.0", CultureInfo.InvariantCulture);

    /// <summary>A label's widest line in ems, from Liberation Sans's advances (rich-text tags skipped, sub/sup at .65).</summary>
    static float GoWidthEm(string s)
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

            line += GoAdvance(c) * scale;
        }

        return Mathf.Max(w, line);
    }

    static float GoAdvance(char c) => c switch
    {
        'i' or 'j' or 'l' or '\'' => .222f,
        ' ' or ',' or '.' or '/' or ':' or ';' or 'f' or 't' or 'I' => .278f,
        'r' or '(' or ')' or '-' => .333f,
        'c' or 'k' or 's' or 'v' or 'x' or 'y' or 'z' => .5f,
        '+' or '=' or '−' => .584f,
        '≈' or '≤' or '±' or '√' => .549f,
        'π' or 'φ' => .7f,
        'w' => .722f,
        'm' => .833f,
        '—' or '→' => 1f,
        >= 'A' and <= 'Z' => .72f,
        _ => .556f,
    };
}
