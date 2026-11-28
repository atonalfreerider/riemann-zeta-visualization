using System;
using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The note's weighted prime sum S(X) = Σ_{n ≤ X} Λ(n)(X/n − 1) − X log X + (1 + γ)X and its prediction from the zeta zeros
/// (the grh segments; exp:grh:wobble). Four pictures in the plane of the page round GrhWobbleOrigin O (x to the right, y up,
/// the camera looking down +z):
///   P1, at O: the zeros' chain. Zero j (height γ_j, j = 1 … K) is an arrow 2/(¼ + γ_j²) long, turned by γ_j·log X from
///       straight up (the real axis points up the page, +Im to the left), the arrows head to tail from the base O; so the
///       tip's height is k·R(X), R(X) = Σ 2cos(γ log X)/(¼ + γ²) = (S(X) − log 2π + T(X))/√X, at k = 14/Band world units
///       per unit of R. On the line no arrow can grow, and the chain never leaves the disc of radius Band = 2 + γ − log 4π
///       (14 units). To its right, from x = 18, the chart of R against log X (3 units per unit of log X, y = k·R as for the
///       chain), so the tip's shadow falls straight across onto it.
///   P2, at O + (20, 72): the two mirrors of the critical strip (Re s at 12 units per unit, Im s at 1.1, ½ at the centre):
///       s ↦ 1 − s, a half turn about ½, and s ↦ s̄; on the line they agree, so ρ(1 − ρ) = |ρ|² > 0.
///   P3, at O + (122, 0): π(x) − li(x) in units of Schoenfeld's √x log x/8π.
///   P4, at O + (194, 0): E8's eight hours, (π(x; 30, a) − li(x)/8) ÷ (√x/log x), the squares' hours 1 and 19 below the six.
/// Parameters (exp:tw:gw.KEY:TO:SECONDS), every one read every frame:
///   gw.k           0 … 10 000: zeros in the chain (the arrows below ⌊K⌋ whole, the next one scaled by the fraction) and in
///                  the chart's prediction (default 0)
///   gw.chain       0 … 1: the chain's arrows (default 1)
///   gw.mag         (1): the chain drawn this many times larger about its foot (the first three arrows, close up)
///   gw.labels      0 … 1: "zero ½ + 14.13i", "zero ½ + 21.02i", "zero ½ + 25.01i" beside the first three arrows' heads (each placed
///                  clear of the chain, with a thin leader when it has to sit out)
///   gw.disc        0 … 1: the disc of radius Band round the base, and its label
///   gw.trail       0 … 1: the tip's path over the last 1.5 of log X (the first 400 zeros), fading behind it
///   gw.ghost       0 … 1: arrow 1 morphs into the ghost: zero 1 moved to ¾ + iγ₁ (β = GrhData.GhostBeta) with its mirror
///                  at ¼ + iγ₁ (red, "zero at ¾"); it grows like X^¼
///   gw.chart       0 … 1: the chart's frame, ticks and caption
///   gw.band        0 … 1: the band ±Band (white, dashed)
///   gw.exact       0 … 1: R(X) counted from the primes (gold)
///   gw.pred        0 … 1: the zeros' prediction with K = gw.k zeros (cyan; the two rows of GrhData.WobbleK round K,
///                  blended geometrically in K; nothing for K < 1)
///   gw.ghostcurve  0 … 1: the prediction with the ghost (red), clipped to the frame
///   gw.upto        log X up to which the three curves are drawn (default 18.6)
///   gw.dot         0 … 1: a gold dot on the primes' curve at gw.logx (one point of the gold curve, before it is drawn)
///   gw.cyan        0 … 1: the zeros' arrows (and their tip) drawn cyan instead of gold, the colour of the zeros' curve
///   gw.curveglow   (1): the glow of the chart's gold and cyan curves (low keeps their colours apart where they agree)
///   gw.golddim     (1): the gold curve's alpha factor: under the cyan one set it low (.35), so where the two agree the cyan line
///                  shows on a gold underlay instead of both blooming into one white band
///   gw.ytitle      0 … 1: "the wobble ÷ √X" over the chart's top-left corner
///   gw.legend      0 … 1: under it, "gold: from the primes" and, while gw.pred shows, "cyan: from the first K zeros"
///                  (K live, from gw.k)
///   gw.shadow      0 … 1: the tip (a white dot), its shadow (a dashed line straight across to the chart), a white dot on
///                  the exact curve and a cursor line at gw.logx
///   gw.logx        log X, the dial (default ln 2)
///   gw.hud         0 … 1: "X = …" and the wobble ÷ √X from the primes, top right
///   gw.mirror      0 … 1: P2, the strip, its lines and ρ = ½ + iγ₁
///   gw.turn        0 … 1: a copy of ρ turns about ½ by gw.turn·180° to 1 − ρ
///   gw.flip        0 … 1: a copy of ρ drops straight down to ρ̄
///   gw.mghost      0 … 1: ρ slides off the line to ¾ + iγ₁ and turns red; its two images part
///   gw.schoen      0 … 1: P3;  gw.schoenx: log x up to which its data is drawn (default 18.42)
///   gw.hours       0 … 1: P4;  gw.hoursx: log x up to which the hours are drawn (default 18.42)
/// Verb: exp:grh:wobbleflare:PART, a flare at a callout point. Callouts: exp:callgrh:wobble/PART (GrhWobblePoint).
/// </summary>
public partial class SacksSpiral
{
    // P1: the disc's radius; the chart from x = 18, 3 units per unit of log X up to 18.6, ±20 units tall
    const float GwDiscR = 14f, GwChartLeft = 18f, GwPerLog = 3f, GwLogMax = 18.6f, GwChartHalf = 20f;
    const int GwTrailN = 200, GwTrailZeros = 400, GwHeadCount = 12;
    // P2: Re s at 12 units per unit, Im s at 1.1, the strip drawn for |t| ≤ 16; P3 and P4 are 44 × 30
    const float GwReScale = 12f, GwImScale = 1.1f, GwStripT = 16f, GwPanelW = 44f, GwPanelH = 30f;
    const ulong GwSeed = 1469598103934665603UL;
    static readonly Vector3 GwMirrorAt = new(20f, 72f, 0f), GwSchoenAt = new(122f, 0f, 0f), GwHoursAt = new(194f, 0f, 0f);
    static readonly float GwLn2 = Mathf.Log(2f);
    static readonly double[] GwFallbackZeros = { 14.134725141734693, 21.022039638771555, 25.010857580145688 };
    // a callout target cannot carry ':' (exp: actions are split there): "arrow=3", "arrow#3", "arrow_3", "arrow3" all work
    static readonly char[] GwSeparators = { ':', '=', '#', '_', '-', ' ', '/' };
    // the sides a chain tag may take round its arrow's head (every 22.5°), and how far out (beyond the first, with a leader)
    static readonly Vector2[] GwDirs = GwSides(16);
    static readonly float[] GwTagOut = { 0f, 1.2f, 2.6f, 4.5f, 6.5f };

    static Vector2[] GwSides(int n)
    {
        Vector2[] d = new Vector2[n];
        for (int i = 0; i < n; i++) d[i] = new Vector2(Mathf.Cos(i * 2f * Mathf.PI / n), Mathf.Sin(i * 2f * Mathf.PI / n));
        return d;
    }

    // ρ̄ without a combining macron (the font's sits after the letter, not over it): ρ, back over it, a raised bar
    const string GwRhoBar = "ρ<space=-0.549em><voffset=-0.1em>¯</voffset>";

    /// <summary>A LiveMesh faded as a whole (its tint), rebuilt only when its signature changes while it is shown.</summary>
    class GwMesh
    {
        public readonly LiveMesh M;
        public ulong Sig = ulong.MaxValue;
        float alpha = -1f;

        public GwMesh(Transform parent, string name, float glow, int order) => M = new LiveMesh(parent, name, glow, order);

        /// <summary>Fade the mesh to <paramref name="a"/>; false when it is out (hidden, and not to be rebuilt).</summary>
        public bool Show(float a)
        {
            bool on = a > .002f;
            GameObject g = M.Renderer.gameObject;
            if (g.activeSelf != on) g.SetActive(on);
            if (on && Mathf.Abs(a - alpha) > .0005f)
            {
                alpha = a;
                Factory.SetColor(M.Renderer, new Color(1f, 1f, 1f, Mathf.Clamp01(a)));
            }

            return on;
        }

        /// <summary>True (and remembered) when the picture's signature differs from the one last drawn.</summary>
        public bool Changed(ulong sig)
        {
            if (sig == Sig) return false;
            Sig = sig;
            return true;
        }
    }

    /// <summary>A scene label with its text box measured once (world units about its anchor) and cheap per-frame updates.</summary>
    class GwLabel
    {
        public readonly TextBox Box;
        public float MinX, MaxX, MinY, MaxY;
        public Vector3 At;
        Color col;
        float alpha = -1f;
        bool on = true;

        public GwLabel(TextBox box, Color c)
        {
            Box = box;
            col = c;
            At = box.transform.position;
        }

        public float W => MaxX - MinX;
        public float H => MaxY - MinY;
        public float MidX => (MinX + MaxX) * .5f;
        public float MidY => (MinY + MaxY) * .5f;

        public void Measure(string text, float size, TextAlignmentOptions align)
        {
            TMP_Text t = Box.TextField;
            t.ForceMeshUpdate();
            Bounds b = t.textBounds;
            if (b.size.x > 1e-3f && b.size.x < 1e4f && b.size.y > 1e-3f && b.size.y < 1e4f)
            {
                MinX = b.min.x;
                MaxX = b.max.x;
                MinY = b.min.y;
                MaxY = b.max.y;
                return;
            }

            // no text mesh yet: about half an em a character
            int lines = 1, len = 0, longest = 0;
            bool tag = false;
            foreach (char ch in text)
            {
                if (ch == '<') tag = true;
                else if (ch == '>') tag = false;
                else if (ch == '\n')
                {
                    lines++;
                    longest = Math.Max(longest, len);
                    len = 0;
                }
                else if (!tag) len++;
            }

            longest = Math.Max(longest, len);
            float em = size * LabelBoost * .1f, wd = longest * .52f * em, ht = lines * 1.15f * em;
            MinX = align == TextAlignmentOptions.Left ? 0f : align == TextAlignmentOptions.Right ? -wd : -wd * .5f;
            MaxX = MinX + wd;
            MinY = -ht * .5f;
            MaxY = ht * .5f;
        }

        public void Move(Vector3 pos)
        {
            if (pos == At) return;
            At = pos;
            Box.transform.position = pos;
        }

        public void Set(float a)
        {
            bool show = a > .01f;
            if (show != on)
            {
                Box.gameObject.SetActive(show);
                on = show;
            }

            if (!show || Mathf.Abs(a - alpha) < .002f) return;
            alpha = a;
            Box.TextField.alpha = Mathf.Clamp01(a);
        }

        public void Set(Vector3 pos, float a)
        {
            Move(pos);
            Set(a);
        }

        public void Tint(Color c)
        {
            if (c == col) return;
            col = c;
            Box.TextField.color = new Color(c.r, c.g, c.b, alpha < 0f ? 1f : Mathf.Clamp01(alpha));
        }
    }

    /// <summary>A series for GwPlot: shorts (rows A and B blended by T) or floats, times Scale. No delegates, no allocation.</summary>
    struct GwSeries
    {
        public short[] S;
        public float[] F;
        public int A, B;
        public float T;
        public double Scale;

        public double At(int i) => S != null ? (S[A + i] + (S[B + i] - S[A + i]) * (double)T) * Scale : F[A + i] * Scale;
    }

    class GwScene
    {
        public Vector3 O;
        public Transform Chain, Disc, Shadow, Chart, Band, Exact, Pred, Ghost, Mirrors, Schoen, Hours;
        public GwMesh Arrows, Trail, Leaders, DiscMesh, ShadowMesh, Axes, BandMesh, ExactMesh, PredMesh, GhostMesh, Panel, Moves, DotMesh;
        public GwMesh SchoenAxes, SchoenData, HourAxes, HourMeans, HourCurves;
        public GrhChart C1, C3, C4;
        public double[] Gamma, Len;
        public float[] Width;                 // arrow j's width ÷ the base width
        public int NZ;
        public double Scale;                  // k: world units per unit of R (14 / Band)
        public Vector3[] Verts;               // the chain as drawn: Verts[0] the base, Verts[j] the head of arrow j
        public int Count;                     // arrows drawn (the last one may be partial)
        public Vector3 Tip;
        public float ShadowX;                 // the chart's x at gw.logx
        public ulong ChainSig = ulong.MaxValue, TagSig = ulong.MaxValue;
        public readonly double[] TrailRe = new double[GwTrailN], TrailIm = new double[GwTrailN];
        public readonly Vector3[] TrailPts = new Vector3[GwTrailN];
        public int TrailCount;
        public readonly GwLabel[] Tags = new GwLabel[4];   // γ₁, γ₂, γ₃ by their arrows' heads; "zero at ¾" by the ghost's
        public readonly Vector3[] TagAt = new Vector3[4];
        public readonly int[] TagDir = { -1, -1, -1, -1 };
        public readonly Rect[] TagRects = new Rect[4];
        public readonly bool[] Leader = new bool[4];
        public readonly Vector3[] LeaderFrom = new Vector3[4], LeaderTo = new Vector3[4];
        public readonly float[] TagAlpha = new float[4];
        public GwLabel DiscTag, BandTag, Caption, TickUp, TickZero, TickDown, YTitle, Legend;
        public int LegendK = -2;
        public float CurveGlow = 1f;
        public GwLabel[] XTicks;
        public GwLabel Rho, Half, Re0, Re1, TurnTag, FlipTag, OnLine, OffLine;
        public GwLabel SchoenTitle, SchoenTag;
        public GwLabel[] SchoenTicks;
        public GwLabel HoursTitle, RedTag, GoldTag, HourTickM1, HourTick0;
        public GwLabel[] HourTicks;
        public bool[] RedRow;
        public double RedMean, GoldMean;
        public long HudX = long.MinValue;
        public int HudV = int.MinValue;
        public string HudText = "";
        public bool HudOn;

        public bool Alive => Chain != null && Disc != null && Shadow != null && Chart != null && Band != null && Exact != null && Pred != null
                             && Ghost != null && Mirrors != null && Schoen != null && Hours != null;
    }

    GwScene gw;

    // ---- set-up ----------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:wobble — build the four pictures (meshes and labels all made here, so mute and focus find them) and start the loop.</summary>
    void GrhWobbleInit()
    {
        ClearTweens("gw.");
        GwRemoveOld();
        Vector3 O = GrhWobbleOrigin;
        GwScene s = new() { O = O };
        gw = s;
        double[] zs = GwZeros(out int nz);
        s.NZ = nz;
        s.Gamma = zs;
        s.Len = new double[nz];
        s.Width = new float[nz];
        for (int j = 0; j < nz; j++) s.Len[j] = 2.0 / (.25 + zs[j] * zs[j]);
        // the first arrow about 0.35 units wide at a typical framing, the others thinner with the square root of their length
        for (int j = 0; j < nz; j++) s.Width[j] = j == 0 ? 2.9f : Mathf.Max(.12f, 2.9f * (float)Math.Sqrt(s.Len[j] / s.Len[0]));
        s.Verts = new Vector3[nz + 1];
        s.Scale = GwDiscR / GrhData.Band;

        // one top-level group for every part a script may mute, focus or pulse on its own
        s.Chain = ExpGroup("GRH wobble chain").transform;
        s.Disc = ExpGroup("GRH wobble disc").transform;
        s.Shadow = ExpGroup("GRH wobble shadow").transform;
        s.Chart = ExpGroup("GRH wobble chart").transform;
        s.Band = ExpGroup("GRH wobble band").transform;
        s.Exact = ExpGroup("GRH wobble exact").transform;
        s.Pred = ExpGroup("GRH wobble prediction").transform;
        s.Ghost = ExpGroup("GRH wobble ghost curve").transform;
        s.Mirrors = ExpGroup("GRH wobble mirrors").transform;
        s.Schoen = ExpGroup("GRH wobble schoenfeld").transform;
        s.Hours = ExpGroup("GRH wobble hours").transform;

        s.DiscMesh = new GwMesh(s.Disc, "disc", Factory.SoftGlowIntensity, -12);
        s.Trail = new GwMesh(s.Chain, "trail", Factory.SoftGlowIntensity, -6);
        s.Arrows = new GwMesh(s.Chain, "arrows", Factory.GlowIntensity, -5);
        s.Leaders = new GwMesh(s.Chain, "leaders", Factory.NoGlow, -5);
        s.ShadowMesh = new GwMesh(s.Shadow, "shadow", Factory.SoftGlowIntensity, -4);
        s.Axes = new GwMesh(s.Chart, "axes", Factory.NoGlow, -11);
        s.BandMesh = new GwMesh(s.Band, "band", Factory.NoGlow, -10);
        // the ghost in the soft glow, so its red is not bloomed to white
        s.GhostMesh = new GwMesh(s.Ghost, "ghost", Factory.SoftGlowIntensity, -9);
        s.ExactMesh = new GwMesh(s.Exact, "exact", Factory.GlowIntensity, -8);
        s.DotMesh = new GwMesh(s.Exact, "point", Factory.GlowIntensity, -6);
        s.PredMesh = new GwMesh(s.Pred, "prediction", Factory.GlowIntensity, -7);
        s.Panel = new GwMesh(s.Mirrors, "strip", Factory.SoftGlowIntensity, -11);
        s.Moves = new GwMesh(s.Mirrors, "moves", Factory.GlowIntensity, -5);
        s.SchoenAxes = new GwMesh(s.Schoen, "axes", Factory.NoGlow, -11);
        s.SchoenData = new GwMesh(s.Schoen, "data", Factory.GlowIntensity, -8);
        s.HourAxes = new GwMesh(s.Hours, "axes", Factory.NoGlow, -11);
        s.HourCurves = new GwMesh(s.Hours, "hours", Factory.SoftGlowIntensity, -8);
        s.HourMeans = new GwMesh(s.Hours, "means", Factory.SoftGlowIntensity, -7);
        s.C1 = GwFrame(1, s.Chart);
        s.C3 = GwFrame(3, s.Schoen);
        s.C4 = GwFrame(4, s.Hours);

        GwLabelsP1(s, zs);
        GwLabelsP2(s, zs[0]);
        GwLabelsP3(s);
        GwLabelsP4(s);
        StartCoroutine(GwLoop(s));
    }

    /// <summary>Remove an earlier build: its top-level groups and their meshes (TMP keeps its own).</summary>
    void GwRemoveOld()
    {
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (!g.name.StartsWith("GRH wobble", StringComparison.Ordinal)) continue;
            foreach (MeshFilter f in g.GetComponentsInChildren<MeshFilter>(true))
                if (f.sharedMesh != null && f.GetComponent<TMP_Text>() == null) Destroy(f.sharedMesh);
            g.gameObject.SetActive(false);
            Destroy(g.gameObject);
        }
    }

    static double[] GwZeros(out int n)
    {
        double[] zs = Main.Instance != null ? Main.Instance.zetaZeroValues : null;
        if (zs == null || zs.Length == 0) zs = GwFallbackZeros;
        n = zs.Length;
        return zs;
    }

    /// <summary>The frames of P1 (1), P3 (3) and P4 (4), with a GameObject under <paramref name="parent"/> (or none, for callouts).</summary>
    GrhChart GwFrame(int which, Transform parent)
    {
        Vector3 O = GrhWobbleOrigin;
        float top = (float)(GwChartHalf * GrhData.Band / GwDiscR); // R at the frame's top edge: y = k·R = 20
        return which switch
        {
            1 => GwChartOf(parent, O + new Vector3(GwChartLeft + GwLogMax * GwPerLog * .5f, 0f, 0f), GwLogMax * GwPerLog, 2f * GwChartHalf, 0f, GwLogMax, -top, top),
            3 => GwChartOf(parent, O + GwSchoenAt, GwPanelW, GwPanelH, (float)Math.Log(2657), (float)Math.Log(1e8), -1.25f, 1.25f),
            _ => GwChartOf(parent, O + GwHoursAt, GwPanelW, GwPanelH, (float)Math.Log(1e3), (float)Math.Log(1e8), -1.3f, .9f),
        };
    }

    GrhChart GwChartOf(Transform parent, Vector3 centre, float w, float h, float x0, float x1, float y0, float y1) =>
        parent != null
            ? GrhNewChart(parent, "frame", centre, w, h, x0, x1, y0, y1)
            : new GrhChart { Origin = centre - new Vector3(w * .5f, h * .5f, 0f), W = w, H = h, X0 = x0, X1 = x1, Y0 = y0, Y1 = y1 };

    GwLabel GwTag(Transform parent, string text, Vector3 pos, float size, Color col, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        TextBox b = ExpLabelWide(parent, text, pos, size, col, align);
        Outline(b.TextField);
        GwLabel l = new(b, col);
        l.Measure(text, size, align);
        return l;
    }

    /// <summary>Where a label goes so that the point (ax, ay) of its text (0, 0 lower left … 1, 1 upper right) lands on p.</summary>
    static Vector3 GwAt(GwLabel l, Vector3 p, float ax, float ay) =>
        new(p.x - Mathf.Lerp(l.MinX, l.MaxX, ax), p.y - Mathf.Lerp(l.MinY, l.MaxY, ay), p.z - .15f);

    static string GwF(double v, string fmt) => v.ToString(fmt, CultureInfo.InvariantCulture);

    /// <summary>An x tick label under the axis: its digits' baseline (not its top, which a superscript raises) 1.3 units plus a cap below.</summary>
    static Vector3 GwTickAt(GwLabel t, GrhChart c, double lx, float size) =>
        GwAt(t, c.P(lx, c.Y0) + Vector3.down * (1.3f + .72f * size * LabelBoost * .1f), .5f, 0f);

    void GwLabelsP1(GwScene s, double[] zs)
    {
        Vector3 O = s.O;
        GrhChart c = s.C1;
        for (int j = 0; j < 3; j++) s.Tags[j] = GwTag(s.Chain, $"zero  ½ + {GwF(j < zs.Length ? zs[j] : 0, "0.00")}i", O, 16f, GrhGold);
        s.Tags[3] = GwTag(s.Chain, "zero at ¾", O, 16f, GrhRed);
        // the disc's radius, under its lower right (its right end clear of the chart's left edge at x = 18)
        s.DiscTag = GwTag(s.Disc, $"radius 2 + γ<sub>E</sub> − log 4π = {GwF(GrhData.Band, "0.0000")}", O, 20f, Color.white, TextAlignmentOptions.Right);
        s.DiscTag.Move(GwAt(s.DiscTag, O + new Vector3(GwChartLeft - 2f, -GwDiscR - 2.3f, 0f), 1f, 1f));
        // x ticks at X = 10 … 10⁸ and the caption under them
        s.XTicks = new GwLabel[8];
        float lowest = float.MaxValue;
        for (int n = 1; n <= 8; n++)
        {
            double lx = n * Math.Log(10);
            GwLabel t = GwTag(s.Chart, GrhPow10(lx), O, 16f, GrhAxis);
            t.Move(GwTickAt(t, c, lx, 16f));
            lowest = Mathf.Min(lowest, t.At.y + t.MinY);
            s.XTicks[n - 1] = t;
        }

        s.Caption = GwTag(s.Chart, "X (log scale)", O, 18f, GrhAxis);
        s.Caption.Move(GwAt(s.Caption, new Vector3(c.XAt((c.X0 + c.X1) * .5), lowest - .6f, O.z), .5f, 1f));
        // the chart's title and its legend, over its top-left corner (the legend's text follows gw.k)
        Vector3 corner = c.P(c.X0, 0) + Vector3.up * GwChartHalf;
        s.YTitle = GwTag(s.Chart, "the wobble ÷ √X", O, 20f, Color.white, TextAlignmentOptions.Left);
        s.YTitle.Move(GwAt(s.YTitle, corner + Vector3.up * 2.6f, 0f, .5f));
        s.Legend = GwTag(s.Chart, Tint(GrhGold, "gold: from the primes"), O, 16f, Color.white, TextAlignmentOptions.Left);
        // inside the frame's top-left corner, over the band (the curves stay within ±0.046, the frame reaches ±0.066)
        s.Legend.Move(GwAt(s.Legend, corner + new Vector3(.8f, -3.2f, 0f), 0f, .5f));
        // y ticks: the band's edges and 0
        s.TickUp = GwTag(s.Chart, GwF(GrhData.Band, "0.000"), O, 16f, GrhAxis, TextAlignmentOptions.Right);
        s.TickZero = GwTag(s.Chart, "0", O, 16f, GrhAxis, TextAlignmentOptions.Right);
        s.TickDown = GwTag(s.Chart, "−" + GwF(GrhData.Band, "0.000"), O, 16f, GrhAxis, TextAlignmentOptions.Right);
        s.TickUp.Move(GwAt(s.TickUp, c.P(c.X0, GrhData.Band) + Vector3.left * 1.3f, 1f, .5f));
        s.TickZero.Move(GwAt(s.TickZero, c.P(c.X0, 0) + Vector3.left * 1.3f, 1f, .5f));
        s.TickDown.Move(GwAt(s.TickDown, c.P(c.X0, -GrhData.Band) + Vector3.left * 1.3f, 1f, .5f));
        // the band's label just past its right end (two lines, so it stays clear of Schoenfeld's chart at x = 100)
        s.BandTag = GwTag(s.Band, $"±{GwF(GrhData.Band, "0.0000")} √X\n(if RH)", O, 15f, Color.white, TextAlignmentOptions.Left);
        s.BandTag.Move(GwAt(s.BandTag, c.P(c.X1, GrhData.Band) + Vector3.right * .9f, 0f, .5f));
    }

    void GwLabelsP2(GwScene s, double g1)
    {
        Vector3 H = s.O + GwMirrorAt;
        float yr = (float)(g1 * GwImScale);
        double b = GrhData.GhostBeta, mr = b * (1 - b) + g1 * g1, mi = g1 * (1 - 2 * b);
        s.Rho = GwTag(s.Mirrors, "ρ", H, 20f, GrhGold, TextAlignmentOptions.Left);
        s.Half = GwTag(s.Mirrors, "½", H, 18f, Color.white, TextAlignmentOptions.Right);
        s.Half.Move(GwAt(s.Half, H + new Vector3(-.8f, -1.3f, 0f), 1f, .5f));
        s.Re0 = GwTag(s.Mirrors, "0", H, 13f, GrhAxis, TextAlignmentOptions.Right);
        s.Re0.Move(GwAt(s.Re0, GwS(H, 0, 0) + new Vector3(-.5f, -1.1f, 0f), 1f, .5f));
        s.Re1 = GwTag(s.Mirrors, "1", H, 13f, GrhAxis, TextAlignmentOptions.Left);
        s.Re1.Move(GwAt(s.Re1, GwS(H, 1, 0) + new Vector3(.5f, -1.1f, 0f), 0f, .5f));
        s.TurnTag = GwTag(s.Mirrors, "1 − ρ  (a half turn about ½)", H, 15f, Color.white, TextAlignmentOptions.Right);
        s.FlipTag = GwTag(s.Mirrors, GwRhoBar + "  (the mirror image)", H, 15f, Color.white, TextAlignmentOptions.Left);
        s.OnLine = GwTag(s.Mirrors, $"on the line:  1 − ρ = {GwRhoBar},\nso  ρ(1 − ρ) = |ρ|² = {GwF(.25 + g1 * g1, "0.00")}", H, 22f, GrhGold);
        s.OffLine = GwTag(s.Mirrors, $"off the line: two different points,\nρ(1 − ρ) = {GwF(mr, "0.00")} {(mi < 0 ? "−" : "+")} {GwF(Math.Abs(mi), "0.00")}i", H, 20f, GrhRed);
        // under the panel: the images' tags in a row below where they land, then the verdict
        float top = H.y - yr - 3.6f - s.TurnTag.H * .5f - 1f;
        s.OnLine.Move(GwAt(s.OnLine, new Vector3(H.x, top, H.z), .5f, 1f));
        s.OffLine.Move(GwAt(s.OffLine, new Vector3(H.x, top, H.z), .5f, 1f));
    }

    void GwLabelsP3(GwScene s)
    {
        GrhChart c = s.C3;
        double mid = (c.X0 + c.X1) * .5;
        s.SchoenTitle = GwTag(s.Schoen, "π(x) − li(x), in units of √x log x / 8π", s.O, 17f, Color.white);
        s.SchoenTitle.Move(GwAt(s.SchoenTitle, c.P(mid, c.Y1) + Vector3.up * 1.4f, .5f, 0f));
        // inside the band's upper half, which the data (all below zero up to 10⁸) never reaches
        s.SchoenTag = GwTag(s.Schoen, "±√x log x / 8π  (Schoenfeld 1976, if RH)", s.O, 14f, Color.white, TextAlignmentOptions.Right);
        s.SchoenTag.Move(GwAt(s.SchoenTag, c.P(c.X1, 1) + new Vector3(-.8f, -1.2f, 0f), 1f, 1f));
        s.SchoenTicks = new GwLabel[5];
        for (int n = 4; n <= 8; n++)
        {
            double lx = n * Math.Log(10);
            GwLabel t = GwTag(s.Schoen, GrhPow10(lx), s.O, 16f, GrhAxis);
            t.Move(GwTickAt(t, c, lx, 16f));
            s.SchoenTicks[n - 4] = t;
        }
    }

    void GwLabelsP4(GwScene s)
    {
        GrhChart c = s.C4;
        GwHourMeans(out s.RedMean, out s.GoldMean);
        s.RedRow = new bool[GrhData.Hours.Length];
        for (int h = 0; h < s.RedRow.Length; h++) s.RedRow[h] = GwSquareHour(GrhData.Hours[h]);
        s.HoursTitle = GwTag(s.Hours, "(π(x; 30, a) − li(x)/8) ÷ (√x / log x)", s.O, 17f, Color.white);
        s.HoursTitle.Move(GwAt(s.HoursTitle, c.P((c.X0 + c.X1) * .5, c.Y1) + Vector3.up * 1.4f, .5f, 0f));
        s.RedTag = GwTag(s.Hours, "hours 1, 19:\nthe squares", s.O, 15f, GrhRed, TextAlignmentOptions.Left);
        s.RedTag.Move(GwAt(s.RedTag, c.P(c.X1, s.RedMean) + Vector3.right * 1.2f, 0f, .5f));
        s.GoldTag = GwTag(s.Hours, "the other six", s.O, 15f, GrhGold, TextAlignmentOptions.Left);
        s.GoldTag.Move(GwAt(s.GoldTag, c.P(c.X1, s.GoldMean) + Vector3.right * 1.2f, 0f, .5f));
        s.HourTicks = new GwLabel[6];
        for (int n = 3; n <= 8; n++)
        {
            double lx = n * Math.Log(10);
            GwLabel t = GwTag(s.Hours, GrhPow10(lx), s.O, 16f, GrhAxis);
            t.Move(GwTickAt(t, c, lx, 16f));
            s.HourTicks[n - 3] = t;
        }

        s.HourTickM1 = GwTag(s.Hours, "−1", s.O, 16f, GrhAxis, TextAlignmentOptions.Right);
        s.HourTickM1.Move(GwAt(s.HourTickM1, c.P(c.X0, -1) + Vector3.left * 1.3f, 1f, .5f));
        s.HourTick0 = GwTag(s.Hours, "0", s.O, 16f, GrhAxis, TextAlignmentOptions.Right);
        s.HourTick0.Move(GwAt(s.HourTick0, c.P(c.X0, 0) + Vector3.left * 1.3f, 1f, .5f));
    }

    /// <summary>An hour where the squares of primes land: a² mod 30 for an hour a (1 and 19).</summary>
    static bool GwSquareHour(int hour)
    {
        foreach (int a in GrhData.Hours)
            if (a * a % 30 == hour)
                return true;
        return false;
    }

    /// <summary>The mean of the squares' hours and of the other six over all of GrhData.HourE (x from 10³ to 10⁸).</summary>
    static void GwHourMeans(out double red, out double gold)
    {
        int m = GrhData.HourLogX.Length, rn = 0, gn = 0;
        double rs = 0, gs = 0;
        for (int h = 0; h < GrhData.Hours.Length; h++)
        {
            bool sq = GwSquareHour(GrhData.Hours[h]);
            for (int i = 0; i < m; i++)
            {
                double v = GrhData.HourE[h * m + i] * 1e-3;
                if (sq)
                {
                    rs += v;
                    rn++;
                }
                else
                {
                    gs += v;
                    gn++;
                }
            }
        }

        red = rn > 0 ? rs / rn : 0;
        gold = gn > 0 ? gs / gn : 0;
    }

    // ---- the frame loop ----------------------------------------------------------------------------------------------------

    IEnumerator GwLoop(GwScene s)
    {
        while (s == gw && s.Alive)
        {
            GwUpdate(s);
            yield return null;
        }

        if (s.HudOn) Hud(1, "", Color.white);
    }

    void GwUpdate(GwScene s)
    {
        // every parameter, every frame: a key first read by its own tween would jump instead of easing
        float K = Tw("gw.k", 0f), chain = Tw("gw.chain", 1f), labels = Tw("gw.labels", 0f), disc = Tw("gw.disc", 0f);
        float mag = Mathf.Max(.1f, Tw("gw.mag", 1f));
        float trail = Tw("gw.trail", 0f), ghost = Mathf.Clamp01(Tw("gw.ghost", 0f)), shadow = Tw("gw.shadow", 0f), hud = Tw("gw.hud", 0f);
        float logx = Tw("gw.logx", GwLn2), chart = Tw("gw.chart", 0f), band = Tw("gw.band", 0f), exact = Tw("gw.exact", 0f);
        float upto = Tw("gw.upto", GwLogMax), pred = Tw("gw.pred", 0f), ghostCurve = Tw("gw.ghostcurve", 0f);
        float mirror = Tw("gw.mirror", 0f), turn = Mathf.Clamp01(Tw("gw.turn", 0f)), flip = Mathf.Clamp01(Tw("gw.flip", 0f));
        float mghost = Mathf.Clamp01(Tw("gw.mghost", 0f));
        float schoen = Tw("gw.schoen", 0f), schoenx = Tw("gw.schoenx", 18.42f), hours = Tw("gw.hours", 0f), hoursx = Tw("gw.hoursx", 18.42f);

        // line widths follow the zoom, in steps of 4 % (so a camera move redraws only now and then)
        int wq = GwWidthStep(s.O);
        float w = Mathf.Exp(wq * .04f);
        ulong ws = GwMix(GwSeed, wq);
        GwHud(s, hud, logx);

        // P1: the chain, its trail, its tags and its shadow on the chart
        float kc = Mathf.Clamp(K, 0f, s.NZ);
        ulong cs = GwMix(GwMix(GwMix(GwMix(ws, GwQ(kc, 1e-3)), GwQ(logx, 1e-5)), GwQ(ghost, 1e-4)), GwQ(mag, 1e-3));
        if (cs != s.ChainSig)
        {
            s.ChainSig = cs;
            GwChain(s, kc, logx, ghost, mag);
        }

        bool trailOn = s.Trail.Show(trail);
        if (trailOn && s.Trail.Changed(cs)) GwTrail(s, kc, logx, ghost, w);
        bool gammas = labels * chain > .002f, ghostTag = ghost * chain > .002f, discOn = disc > .05f, shadowOn = shadow > .05f;
        bool chartOn = chart > .05f;
        if (gammas || ghostTag)
        {
            int flags = (gammas ? 1 : 0) | (ghostTag ? 2 : 0) | (discOn ? 4 : 0) | (shadowOn ? 8 : 0) | (trailOn ? 16 : 0) | (chartOn ? 32 : 0);
            ulong ts = GwMix(cs, flags);
            if (ts != s.TagSig)
            {
                s.TagSig = ts;
                GwPlaceTags(s, gammas, ghostTag, discOn, shadowOn, trailOn, chartOn, w);
            }
        }

        if (s.Arrows.Show(chain) && s.Arrows.Changed(cs)) GwArrows(s, ghost, w);
        if (s.ShadowMesh.Show(shadow) && s.ShadowMesh.Changed(cs)) GwShadowMesh(s, logx, ghost, w);
        ulong ls = s.TagSig;
        for (int t = 0; t < 4; t++)
        {
            float a = t < 3 ? labels * chain * Mathf.Clamp01(kc - t) : GwRamp(.35f, 1f, ghost) * chain * Mathf.Clamp01(kc);
            if (s.TagDir[t] < 0 || !(t < 3 ? gammas : ghostTag)) a = 0f;
            s.TagAlpha[t] = a;
            s.Tags[t].Set(s.TagAt[t], a);
            ls = GwMix(ls, GwQ(a, .01));
        }

        if (s.Leaders.Show(1f) && s.Leaders.Changed(ls)) GwLeaders(s, w);

        if (s.DiscMesh.Show(disc) && s.DiscMesh.Changed(ws)) GwDiscMesh(s, w);
        s.DiscTag.Set(disc);

        // P1: the chart
        if (s.Axes.Show(chart) && s.Axes.Changed(ws)) GwAxesP1(s, w);
        foreach (GwLabel t in s.XTicks) t.Set(chart);
        s.Caption.Set(chart);
        s.YTitle.Set(Mathf.Clamp01(Tw("gw.ytitle", 0f)));
        float legend = Mathf.Clamp01(Tw("gw.legend", 0f));
        // the legend names the cyan curve only while it shows, with its K
        int lk = pred > .05f && K >= 1f ? Mathf.RoundToInt(Mathf.Clamp(K, 1f, s.NZ)) : -1;
        if (legend > .01f && lk != s.LegendK)
        {
            s.LegendK = lk;
            string g = Tint(GrhGold, "gold: from the primes");
            s.Legend.Box.TextField.text = lk < 0 ? g
                : g + "\n" + Tint(GrhCyan, lk == 1 ? "cyan: from the first zero" : $"cyan: from the first {GrhNum(lk)} zeros");
        }

        s.Legend.Set(legend);
        // the y ticks give way while the tip's shadow runs through them
        s.TickUp.Set(chart * GwClear(s, s.TickUp, shadow));
        s.TickZero.Set(chart * GwClear(s, s.TickZero, shadow));
        s.TickDown.Set(chart * GwClear(s, s.TickDown, shadow));
        if (s.BandMesh.Show(band) && s.BandMesh.Changed(ws)) GwBandP1(s, w);
        s.BandTag.Set(band);
        ulong us = GwMix(ws, GwQ(upto, 1e-4));
        // the curves' glow: low, so gold and cyan keep their colours where they lie on each other
        float curveGlow = Mathf.Clamp(Tw("gw.curveglow", 1f), 0f, 1f);
        if (Mathf.Abs(curveGlow - s.CurveGlow) > .01f)
        {
            s.CurveGlow = curveGlow;
            Factory.SetIntensity(s.ExactMesh.M.Renderer, Factory.GlowIntensity * curveGlow);
            Factory.SetIntensity(s.PredMesh.M.Renderer, Factory.GlowIntensity * curveGlow);
        }

        if (s.ExactMesh.Show(exact * Mathf.Clamp01(Tw("gw.golddim", 1f))) && s.ExactMesh.Changed(us)) GwExactMesh(s, upto, w);
        // one gold point of the primes' curve, at the dial
        if (s.DotMesh.Show(Tw("gw.dot", 0f)) && s.DotMesh.Changed(GwMix(ws, GwQ(logx, 1e-5))))
        {
            LiveMesh dm = s.DotMesh.M;
            dm.Begin();
            if (logx >= GwLn2 - 1e-4f) GwDot(dm, s.C1.P(logx, GwExactAt(logx), .25f), Mathf.Max(.45f, 4.2f * w), GrhGold);
            dm.End();
        }
        // the prediction: the rows of GrhData.WobbleK either side of K, blended geometrically in K
        int[] ks = GrhData.WobbleK;
        int rows = Mathf.Min(ks.Length, GrhData.WobblePred.Length / GrhData.WobbleLogX.Length), r0 = 0;
        while (r0 + 1 < rows && ks[r0 + 1] <= kc) r0++;
        int r1 = Mathf.Min(r0 + 1, rows - 1);
        float f = r1 == r0 || kc <= ks[r0] ? 0f : Mathf.Clamp01((Mathf.Log(kc) - Mathf.Log(ks[r0])) / (Mathf.Log(ks[r1]) - Mathf.Log(ks[r0])));
        if (s.PredMesh.Show(kc >= 1f ? pred : 0f) && s.PredMesh.Changed(GwMix(GwMix(us, r0), GwQ(f, 1e-4)))) GwPredMesh(s, r0, r1, f, upto, w);
        if (s.GhostMesh.Show(ghostCurve) && s.GhostMesh.Changed(us)) GwGhostMesh(s, upto, w);

        // P2: the two mirrors
        if (s.Panel.Show(mirror) && s.Panel.Changed(ws)) GwPanelMesh(s, w);
        ulong ms = GwMix(GwMix(GwMix(ws, GwQ(turn, 1e-4)), GwQ(flip, 1e-4)), GwQ(mghost, 1e-4));
        if (s.Moves.Show(mirror) && s.Moves.Changed(ms)) GwMovesMesh(s, turn, flip, mghost, w);
        GwMirrorTags(s, mirror, turn, flip, mghost);

        // P3: Schoenfeld's band
        if (s.SchoenAxes.Show(schoen) && s.SchoenAxes.Changed(ws)) GwSchoenAxes(s, w);
        if (s.SchoenData.Show(schoen) && s.SchoenData.Changed(GwMix(ws, GwQ(schoenx, 1e-4)))) GwSchoenData(s, schoenx, w);
        s.SchoenTitle.Set(schoen);
        s.SchoenTag.Set(schoen);
        foreach (GwLabel t in s.SchoenTicks) t.Set(schoen);

        // P4: E8's eight hours
        if (s.HourAxes.Show(hours) && s.HourAxes.Changed(ws)) GwHourAxes(s, w);
        if (s.HourMeans.Show(hours) && s.HourMeans.Changed(ws)) GwHourMeanLines(s, w);
        if (s.HourCurves.Show(hours) && s.HourCurves.Changed(GwMix(ws, GwQ(hoursx, 1e-4)))) GwHourCurves(s, hoursx, w);
        s.HoursTitle.Set(hours);
        s.RedTag.Set(hours);
        s.GoldTag.Set(hours);
        s.HourTickM1.Set(hours);
        s.HourTick0.Set(hours);
        foreach (GwLabel t in s.HourTicks) t.Set(hours);
    }

    /// <summary>The base line width as a step: w = e^(0.04·step), w = clamp(distance · .0019, .02, 2) (the distance along the view to the page).</summary>
    static int GwWidthStep(Vector3 o)
    {
        float dist = 100f;
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 cp = cam.transform.position, fwd = cam.transform.forward;
            dist = Vector3.Distance(cp, o);
            if (Mathf.Abs(fwd.z) > .2f)
            {
                float along = (o.z - cp.z) / fwd.z;
                if (along > 0f) dist = along;
            }
        }

        return Mathf.RoundToInt(Mathf.Log(Mathf.Clamp(dist * .0019f, .02f, 2f)) / .04f);
    }

    /// <summary>The readout in the top-right corner (only while shown: the corner is shared): X and the wobble ÷ √X from the primes.</summary>
    void GwHud(GwScene s, float hud, float logx)
    {
        if (hud <= .01f)
        {
            if (s.HudOn) Hud(1, "", Color.white);
            s.HudOn = false;
            return;
        }

        long xr = (long)Math.Round(Math.Exp(logx));
        int vr = (int)Math.Round(GwExactAt(logx) * 1e4);
        if (xr != s.HudX || vr != s.HudV)
        {
            s.HudX = xr;
            s.HudV = vr;
            s.HudText = "X = " + GrhNum(xr) + "\nwobble ÷ √X = " + (vr < 0 ? "−" : "+") + GwF(Math.Abs(vr) / 1e4, "0.0000");
        }

        Hud(1, s.HudText, new Color(1f, 1f, 1f, Mathf.Clamp01(hud)));
        s.HudOn = true;
    }

    // ---- P1: the zeros' chain ------------------------------------------------------------------------------------------------

    /// <summary>The chain's vertices for K zeros at log X, arrow 1 morphed toward the ghost by <paramref name="ghost"/>.</summary>
    void GwChain(GwScene s, float K, float logx, float ghost, float mag = 1f)
    {
        int whole = Mathf.Min((int)K, s.NZ);
        // gw.mag enlarges the chain about its foot (the first arrows, close up); keep it at 1 while the disc or the shadow shows
        double frac = K - whole, lx = logx, kk = s.Scale * mag, ax = 0, ay = 0;
        int count = whole + (frac > 1e-6 && whole < s.NZ ? 1 : 0);
        Vector3 b = s.O;
        s.Verts[0] = b;
        for (int j = 1; j <= count; j++)
        {
            GwArrow(s.Gamma, s.Len[j - 1], j, lx, ghost, out double re, out double im);
            double sc = j <= whole ? 1.0 : frac;
            // Re along +y, Im along −x
            ax -= im * sc * kk;
            ay += re * sc * kk;
            s.Verts[j] = b + new Vector3((float)ax, (float)ay, 0f);
        }

        s.Count = count;
        s.Tip = s.Verts[count];
        s.ShadowX = s.C1.XAt(lx);
    }

    /// <summary>Arrow j as a complex number, 2X^(iγ_j)/(¼ + γ_j²); arrow 1 morphed by <paramref name="ghost"/> into the ghost's Z.</summary>
    static void GwArrow(double[] zs, double len, int j, double lx, float ghost, out double re, out double im)
    {
        double th = zs[j - 1] * lx;
        re = len * Math.Cos(th);
        im = len * Math.Sin(th);
        if (j != 1 || ghost <= 0f) return;
        GwGhostZ(zs[0], lx, out double gr, out double gi);
        re += (gr - re) * ghost;
        im += (gi - im) * ghost;
    }

    /// <summary>
    /// The ghost: zero 1 moved to ρ = β + iγ₁ (β = GrhData.GhostBeta) with its mirror at 1 − β + iγ₁, as one arrow
    /// Z = 2X^(β − ½ + iγ₁)/m + 2X^(½ − β + iγ₁)/m̄, m = ρ(1 − ρ) (|m| = 200.10): Re Z is what the pair adds to the wobble ÷ √X.
    /// </summary>
    static void GwGhostZ(double g1, double lx, out double re, out double im)
    {
        double b = GrhData.GhostBeta, mr = b * (1 - b) + g1 * g1, mi = g1 * (1 - 2 * b), mm = mr * mr + mi * mi;
        double c = Math.Cos(g1 * lx), sn = Math.Sin(g1 * lx), up = 2 * Math.Exp((b - .5) * lx), down = 2 * Math.Exp((.5 - b) * lx);
        // e^(iθ)/m = (c + i·sn)(mr − i·mi)/|m|²,  e^(iθ)/m̄ = (c + i·sn)(mr + i·mi)/|m|²
        re = (up * (c * mr + sn * mi) + down * (c * mr - sn * mi)) / mm;
        im = (up * (sn * mr - c * mi) + down * (sn * mr + c * mi)) / mm;
    }

    void GwArrows(GwScene s, float ghost, float w)
    {
        LiveMesh m = s.Arrows.M;
        m.Begin();
        // a deeper red than GrhRed for the ghost arrow: the arrows' bright glow would bloom GrhRed to pink
        Color arrowCol = Color.Lerp(GrhGold, GrhCyan, Mathf.Clamp01(Tw("gw.cyan", 0f)));
        Color first = Color.Lerp(arrowCol, new Color(1f, .2f, .14f), ghost);
        for (int j = 1; j <= s.Count; j++)
        {
            Vector3 a = s.Verts[j - 1], b = s.Verts[j], d = b - a;
            float len = d.magnitude;
            // shorter than positions here resolve (1/256 of a unit): still summed, just not drawn
            if (len < .003f) continue;
            float wj = w * s.Width[j - 1];
            Color col = j == 1 ? first : arrowCol;
            m.Seg(a, b, col, wj);
            if (j <= GwHeadCount && len > .02f) GwHead(m, b, d / len, Mathf.Min(len * .38f, wj * 3.2f + .15f), col, wj * .85f);
        }

        m.End();
    }

    /// <summary>The tip's path over the last 1.5 of log X (from the first 400 zeros, turned sample to sample), fading behind it.</summary>
    void GwTrail(GwScene s, float K, float logx, float ghost, float w)
    {
        GwTrailPoints(s, K, logx, ghost);
        LiveMesh m = s.Trail.M;
        m.Begin();
        for (int i = 1; i < s.TrailCount; i++)
        {
            float u = i / (float)(s.TrailCount - 1);
            m.Seg(s.TrailPts[i - 1], s.TrailPts[i], new Color(.92f, .95f, 1f, .9f * u * u), w * .9f);
        }

        m.End();
    }

    void GwTrailPoints(GwScene s, float K, float logx, float ghost)
    {
        s.TrailCount = 0;
        double hi = logx, lo = Math.Max(0.0, hi - 1.5);
        if (s.Count == 0 || hi - lo < 1e-4) return;
        int n = GwTrailN, whole = Mathf.Min((int)K, s.NZ), zeros = Mathf.Min(s.Count, GwTrailZeros);
        double dl = (hi - lo) / (n - 1), frac = K - whole, kk = s.Scale;
        Array.Clear(s.TrailRe, 0, n);
        Array.Clear(s.TrailIm, 0, n);
        for (int j = 1; j <= zeros; j++)
        {
            double sc = j <= whole ? 1.0 : frac;
            if (j == 1 && ghost > 0f)
            {
                for (int i = 0; i < n; i++)
                {
                    GwArrow(s.Gamma, s.Len[0], 1, lo + dl * i, ghost, out double re1, out double im1);
                    s.TrailRe[i] += re1 * sc;
                    s.TrailIm[i] += im1 * sc;
                }

                continue;
            }

            double g = s.Gamma[j - 1], len = s.Len[j - 1] * sc;
            double c = Math.Cos(g * lo), sn = Math.Sin(g * lo), cd = Math.Cos(g * dl), sd = Math.Sin(g * dl);
            for (int i = 0; i < n; i++)
            {
                s.TrailRe[i] += len * c;
                s.TrailIm[i] += len * sn;
                double c2 = c * cd - sn * sd;
                sn = sn * cd + c * sd;
                c = c2;
            }
        }

        // the zeros past the 400th move the end by a hair: the path is shifted to end on the tip
        Vector3 b = s.O;
        Vector3 end = b + new Vector3((float)(-s.TrailIm[n - 1] * kk), (float)(s.TrailRe[n - 1] * kk), 0f), shift = s.Tip - end;
        for (int i = 0; i < n; i++) s.TrailPts[i] = b + new Vector3((float)(-s.TrailIm[i] * kk), (float)(s.TrailRe[i] * kk), 0f) + shift;
        s.TrailCount = n;
    }

    /// <summary>
    /// Each tag beside its arrow's head: of 16 sides at 5 distances, the box that crosses the least (arrows, the other tags and
    /// their leaders, the disc's rim and its tag, the y ticks and the chart, the shadow line, the bright end of the trail), a
    /// little nearer and leaning away from the chain, keeping its place unless another is clearly better. A box set out
    /// from the head gets a thin leader back to it. (Checked offline over the dial: none of these crossed for the γ tags or the
    /// ghost's tag at any log X up to 6, K = 3 or 10 000, 9:16 or 16:9.)
    /// </summary>
    void GwPlaceTags(GwScene s, bool gammas, bool ghostTag, bool disc, bool shadow, bool trail, bool chart, float w)
    {
        int placed = 0, nc = Mathf.Min(s.Count, GwHeadCount);
        Vector3 centroid = Vector3.zero;
        for (int i = 0; i <= nc; i++) centroid += s.Verts[i];
        centroid /= nc + 1;
        float gap = .45f + 1.6f * w;
        for (int t = 0; t < 4; t++)
        {
            s.Leader[t] = false;
            int j = t < 3 ? t + 1 : 1;
            if (!(t < 3 ? gammas : ghostTag) || s.Count < j)
            {
                s.TagDir[t] = -1;
                continue;
            }

            GwLabel l = s.Tags[t];
            Vector3 head = s.Verts[j];
            Vector2 away = new(head.x - centroid.x, head.y - centroid.y);
            away = away.sqrMagnitude > 1e-6f ? away.normalized : Vector2.right;
            float best = float.MaxValue, bestOut = 0f;
            int bestId = 0;
            Rect bestR = default;
            for (int e = 0; e < GwTagOut.Length; e++)
                for (int k = 0; k < GwDirs.Length; k++)
                {
                    Vector2 d = GwDirs[k];
                    float g = gap + GwTagOut[e];
                    float ox = d.x > .3f ? g * d.x + l.W * .5f : d.x < -.3f ? g * d.x - l.W * .5f : 0f;
                    float oy = d.y > .3f ? g * d.y + l.H * .5f : d.y < -.3f ? g * d.y - l.H * .5f : 0f;
                    Rect r = new(head.x + ox - l.W * .5f, head.y + oy - l.H * .5f, l.W, l.H);
                    int id = e * GwDirs.Length + k;
                    float sc = .7f * GwTagOut[e] + GwTagScore(s, r, head, GwTagOut[e] > 0f, disc, shadow, trail, chart, placed, t)
                               - 1.2f * Vector2.Dot(d, away) - (id == s.TagDir[t] ? 1.5f : 0f);
                    if (sc < best)
                    {
                        best = sc;
                        bestId = id;
                        bestR = r;
                        bestOut = GwTagOut[e];
                    }
                }

            s.TagDir[t] = bestId;
            s.TagRects[placed++] = bestR;
            s.TagAt[t] = new Vector3(bestR.center.x - l.MidX, bestR.center.y - l.MidY, s.O.z - .2f);
            if (bestOut <= 0f) continue;
            s.Leader[t] = true;
            s.LeaderFrom[t] = head;
            s.LeaderTo[t] = GwNearest(bestR, head);
        }
    }

    float GwTagScore(GwScene s, Rect r, Vector3 head, bool leader, bool disc, bool shadow, bool trail, bool chart, int placed, int t)
    {
        Rect e = new(r.x - .25f, r.y - .25f, r.width + .5f, r.height + .5f);
        float sc = 0f;
        int n = Mathf.Min(s.Count, 40);
        for (int i = 1; i <= n; i++)
            if (GwHits(e, s.Verts[i - 1], s.Verts[i]))
                sc += i <= GwHeadCount ? 10f : 4f;
        for (int i = 0; i < placed; i++)
            if (s.TagRects[i].Overlaps(e))
                sc += 40f;
        for (int u = 0; u < t; u++)
            if (s.Leader[u] && GwHits(e, s.LeaderFrom[u], s.LeaderTo[u]))
                sc += 20f;
        if (leader)
        {
            Vector3 to = GwNearest(r, head);
            for (int i = 0; i < placed; i++)
                if (GwHits(s.TagRects[i], head, to))
                    sc += 20f;
        }

        if (disc)
        {
            if (GwCrosses(e, s.O, GwDiscR)) sc += 8f;
            if (e.Overlaps(GwBox(s.DiscTag))) sc += 40f;
        }

        if (chart)
        {
            if (e.Overlaps(GwBox(s.TickUp)) || e.Overlaps(GwBox(s.TickZero)) || e.Overlaps(GwBox(s.TickDown))) sc += 40f;
            if (e.Overlaps(new Rect(s.C1.Origin.x, s.C1.Origin.y, s.C1.W, s.C1.H))) sc += 12f;
        }

        if (shadow)
        {
            if (GwHits(e, s.Tip, new Vector3(s.ShadowX, s.Tip.y, s.Tip.z))) sc += 8f;
            if (e.Contains(s.Tip)) sc += 8f;
        }

        // the trail fades behind the tip: crossing its bright end costs most
        if (trail)
            for (int i = 4; i < s.TrailCount; i += 4)
                if (GwHits(e, s.TrailPts[i - 4], s.TrailPts[i]))
                {
                    float u = i / (float)(s.TrailCount - 1);
                    sc += 14f * u * u;
                }

        return sc;
    }

    /// <summary>A label's text box in the page, where it stands now.</summary>
    static Rect GwBox(GwLabel l) => new(l.At.x + l.MinX, l.At.y + l.MinY, l.W, l.H);

    static Vector3 GwNearest(Rect r, Vector3 p) => new(Mathf.Clamp(p.x, r.xMin, r.xMax), Mathf.Clamp(p.y, r.yMin, r.yMax), p.z);

    /// <summary>The thin leaders from the heads to the tags set out from them (gold, or red for the ghost's), as faint as their tags.</summary>
    void GwLeaders(GwScene s, float w)
    {
        LiveMesh m = s.Leaders.M;
        m.Begin();
        for (int t = 0; t < 4; t++)
        {
            if (!s.Leader[t] || s.TagAlpha[t] <= .01f) continue;
            Vector3 a = s.LeaderFrom[t], b = s.LeaderTo[t], d = b - a;
            float len = d.magnitude;
            if (len < .5f) continue;
            Color c = t < 3 ? GrhGold : GrhRed;
            m.Seg(a + d * (.3f / len) + Vector3.back * .1f, b + Vector3.back * .1f, new Color(c.r, c.g, c.b, .6f * s.TagAlpha[t]), w * .5f);
        }

        m.End();
    }

    /// <summary>The tip (a white dot), its shadow straight across to the chart, the exact curve's point there and the cursor.</summary>
    void GwShadowMesh(GwScene s, float logx, float ghost, float w)
    {
        LiveMesh m = s.ShadowMesh.M;
        GrhChart c = s.C1;
        m.Begin();
        float x = s.ShadowX, z = s.O.z;
        m.Seg(new Vector3(x, c.Origin.y, z - .05f), new Vector3(x, c.Origin.y + c.H, z - .05f), new Color(1f, 1f, 1f, .42f), w * .45f);
        GwDash(m, s.Tip + Vector3.back * .06f, new Vector3(x, s.Tip.y, z - .06f), new Color(1f, 1f, 1f, .9f), w * .8f, Mathf.Max(1f, 8f * w), Mathf.Max(.7f, 5.6f * w));
        // the primes' curve at the cursor: only where the data starts (X ≥ 2; below it the sample would be clamped) and not
        // while a zero is moved (the chain then follows the ghost, the primes' curve does not)
        if (logx >= GwLn2 - 1e-4f && ghost < .5f) GwDot(m, c.P(logx, GwExactAt(logx), .2f), Mathf.Max(.28f, 2.8f * w), Color.white);
        GwDot(m, s.Tip + Vector3.back * .2f, Mathf.Max(.3f, 3.2f * w), Color.white);
        m.End();
    }

    void GwDiscMesh(GwScene s, float w)
    {
        LiveMesh m = s.DiscMesh.M;
        m.Begin();
        GwDot(m, s.O + Vector3.forward * .05f, GwDiscR, new Color(1f, 1f, 1f, .05f), 96);
        GwRing(m, s.O, GwDiscR, new Color(1f, 1f, 1f, .75f), w, 160);
        m.End();
    }

    /// <summary>A y tick label's alpha while the shadow line (at the tip's height) runs through it: down to 0 as it crosses.</summary>
    static float GwClear(GwScene s, GwLabel l, float shadow)
    {
        if (shadow <= .01f) return 1f;
        float x0 = Mathf.Min(s.Tip.x, s.ShadowX), x1 = Mathf.Max(s.Tip.x, s.ShadowX);
        if (l.At.x + l.MaxX < x0 || l.At.x + l.MinX > x1) return 1f;
        float d = Mathf.Abs(s.Tip.y - (l.At.y + l.MidY)) - l.H * .5f;
        return Mathf.Lerp(1f, GwRamp(0f, .8f, d), Mathf.Clamp01(shadow));
    }

    // ---- P1: the chart ------------------------------------------------------------------------------------------------------

    void GwAxesP1(GwScene s, float w)
    {
        LiveMesh m = s.Axes.M;
        GrhChart c = s.C1;
        m.Begin();
        GrhAxes(c, m, w * .8f);
        for (int n = 1; n <= 8; n++) GwXTickMark(m, c, n * Math.Log(10), w);
        GwYTickMark(m, c, GrhData.Band, w);
        GwYTickMark(m, c, 0, w);
        GwYTickMark(m, c, -GrhData.Band, w);
        m.End();
    }

    void GwBandP1(GwScene s, float w)
    {
        LiveMesh m = s.BandMesh.M;
        m.Begin();
        GrhBand(s.C1, m, -GrhData.Band, GrhData.Band, Color.white, 1f, w * .9f);
        m.End();
    }

    void GwExactMesh(GwScene s, float upto, float w)
    {
        LiveMesh m = s.ExactMesh.M;
        m.Begin();
        GwPlot(m, s.C1, GrhData.WobbleLogX, GrhData.WobbleLogX.Length, new GwSeries { S = GrhData.WobbleExact, Scale = 1e-5 }, upto, GrhGold, w * 2.4f, .1f);
        m.End();
    }

    void GwPredMesh(GwScene s, int r0, int r1, float f, float upto, float w)
    {
        LiveMesh m = s.PredMesh.M;
        int n = GrhData.WobbleLogX.Length;
        m.Begin();
        GwPlot(m, s.C1, GrhData.WobbleLogX, n, new GwSeries { S = GrhData.WobblePred, A = r0 * n, B = r1 * n, T = f, Scale = 1e-5 }, upto, GrhCyan, w * 1.05f, .15f);
        m.End();
    }

    void GwGhostMesh(GwScene s, float upto, float w)
    {
        LiveMesh m = s.GhostMesh.M;
        m.Begin();
        GwPlot(m, s.C1, GrhData.WobbleLogX, GrhData.WobbleLogX.Length, new GwSeries { F = GrhData.WobbleGhost, Scale = 1 }, upto, new Color(1f, .25f, .18f), w, .05f);
        m.End();
    }

    // ---- P2: the two mirrors ------------------------------------------------------------------------------------------------

    /// <summary>The point σ + it of P2's s-plane (½ at H).</summary>
    static Vector3 GwS(Vector3 h, double sigma, double t, float lift = 0f) =>
        h + new Vector3((float)((sigma - .5) * GwReScale), (float)(t * GwImScale), -lift);

    void GwPanelMesh(GwScene s, float w)
    {
        LiveMesh m = s.Panel.M;
        Vector3 h = s.O + GwMirrorAt;
        Color axis = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .85f);
        m.Begin();
        m.Quad(GwS(h, 0, -GwStripT, -.05f), GwS(h, 1, -GwStripT, -.05f), GwS(h, 1, GwStripT, -.05f), GwS(h, 0, GwStripT, -.05f), new Color(.55f, .62f, .9f, .07f));
        m.Seg(GwS(h, 0, -GwStripT), GwS(h, 0, GwStripT), axis, w * .8f);
        m.Seg(GwS(h, 1, -GwStripT), GwS(h, 1, GwStripT), axis, w * .8f);
        m.Seg(GwS(h, -1.1, 0), GwS(h, 2.1, 0), axis, w * .8f);
        GwDash(m, GwS(h, .5, -GwStripT, .02f), GwS(h, .5, GwStripT, .02f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .9f), w, Mathf.Max(1f, 8f * w), Mathf.Max(.7f, 5.6f * w));
        GwDot(m, h + Vector3.back * .1f, .45f, Color.white);
        m.End();
    }

    /// <summary>ρ (sliding off the line with gw.mghost), its half turn about ½ and its drop to the mirror image, where they land.</summary>
    void GwMovesMesh(GwScene s, float turn, float flip, float mg, float w)
    {
        LiveMesh m = s.Moves.M;
        Vector3 h = s.O + GwMirrorAt, back = Vector3.back * .1f;
        float yr = (float)(s.Gamma[0] * GwImScale), dx = (float)((GrhData.GhostBeta - .5) * GwReScale) * mg;
        Vector3 r0 = new(dx, yr, 0f), rho = h + r0;
        Vector3 turned = h + GwRot(r0, turn * Mathf.PI), flipped = new(rho.x, h.y + yr * (1f - 2f * flip), h.z);
        Color path = new(1f, 1f, 1f, .85f), copy = Color.Lerp(Color.white, GrhRed, mg);
        float dash = Mathf.Max(1f, 8f * w), gap = Mathf.Max(.7f, 5.6f * w), lw = w * .9f;
        m.Begin();
        // the half turn about ½: the arc the copy sweeps
        if (turn > .002f)
        {
            GwDashArc(m, h + back, r0, turn * Mathf.PI, path, lw, dash, gap);
            if (turn > .04f)
            {
                Vector3 tan = GwRot(new Vector3(-r0.y, r0.x, 0f), turn * Mathf.PI).normalized;
                GwHead(m, turned - tan * .62f + back, tan, Mathf.Min(1f, r0.magnitude * turn * Mathf.PI * .3f), path, lw);
            }
        }

        // the mirror in the real axis: straight down (its path drawn just beside the line it runs along)
        if (flip > .002f)
        {
            Vector3 a = new(rho.x + .9f, rho.y, h.z - .1f), b = new(rho.x + .9f, flipped.y, h.z - .1f);
            GwDash(m, a, b, path, lw, dash, gap);
            if (flip > .04f) GwHead(m, b, Vector3.down, Mathf.Min(1f, (a.y - b.y) * .3f), path, lw);
        }

        // where they land: the same point on the line (a soft ring), two points off it (a red gap between them)
        float both = GwRamp(.85f, 1f, turn) * GwRamp(.85f, 1f, flip);
        if (both > .002f)
        {
            GwRing(m, (turned + flipped) * .5f + back, 1.3f, new Color(1f, 1f, 1f, .7f * both * (1f - GwRamp(0f, .5f, mg))), w * .8f, 40);
            if (mg > .002f) m.Seg(turned + back, flipped + back, new Color(GrhRed.r, GrhRed.g, GrhRed.b, both * mg), w * 1.2f);
        }

        if (turn > .01f) GwDot(m, turned + back * 1.5f, .5f, copy);
        if (flip > .01f) GwDot(m, flipped + back * 1.5f, .5f, copy);
        GwDot(m, rho + back * 2f, .6f, Color.Lerp(GrhGold, GrhRed, mg));
        m.End();
    }

    void GwMirrorTags(GwScene s, float mirror, float turn, float flip, float mg)
    {
        Vector3 h = s.O + GwMirrorAt;
        float yr = (float)(s.Gamma[0] * GwImScale), dx = (float)((GrhData.GhostBeta - .5) * GwReScale) * mg, yLab = h.y - yr - 3.6f;
        s.Rho.Tint(Color.Lerp(GrhGold, GrhRed, mg));
        s.Rho.Set(GwAt(s.Rho, h + new Vector3(dx + .85f, yr + 1.25f, 0f), 0f, .5f), mirror);
        s.Half.Set(mirror);
        s.Re0.Set(.8f * mirror);
        s.Re1.Set(.8f * mirror);
        // each image's tag under where it lands: on the line side by side, off it they part with their points
        s.TurnTag.Set(GwAt(s.TurnTag, new Vector3(h.x - dx - .9f, yLab, h.z), 1f, .5f), mirror * GwRamp(.7f, 1f, turn));
        s.FlipTag.Set(GwAt(s.FlipTag, new Vector3(h.x + dx + .9f, yLab, h.z), 0f, .5f), mirror * GwRamp(.7f, 1f, flip));
        // the verdicts share a place: the first goes over the first half of gw.mghost, the second comes over the second
        float both = GwRamp(.85f, 1f, turn) * GwRamp(.85f, 1f, flip);
        s.OnLine.Set(mirror * both * (1f - GwRamp(0f, .5f, mg)));
        s.OffLine.Set(mirror * GwRamp(.5f, 1f, mg));
    }

    // ---- P3 and P4 ----------------------------------------------------------------------------------------------------------

    void GwSchoenAxes(GwScene s, float w)
    {
        LiveMesh m = s.SchoenAxes.M;
        GrhChart c = s.C3;
        m.Begin();
        GrhAxes(c, m, w * .8f);
        GrhBand(c, m, -1, 1, Color.white, 1f, w * .9f);
        for (int n = 4; n <= 8; n++) GwXTickMark(m, c, n * Math.Log(10), w);
        m.End();
    }

    void GwSchoenData(GwScene s, float x, float w)
    {
        LiveMesh m = s.SchoenData.M;
        m.Begin();
        GwPlot(m, s.C3, GrhData.SchoenLogX, GrhData.SchoenLogX.Length, new GwSeries { S = GrhData.SchoenR, Scale = 1e-3 }, x, GrhGold, w * 1.2f, .1f);
        m.End();
    }

    void GwHourAxes(GwScene s, float w)
    {
        LiveMesh m = s.HourAxes.M;
        GrhChart c = s.C4;
        m.Begin();
        GrhAxes(c, m, w * .8f);
        for (int n = 3; n <= 8; n++) GwXTickMark(m, c, n * Math.Log(10), w);
        GwYTickMark(m, c, -1, w);
        GwYTickMark(m, c, 0, w);
        m.End();
    }

    void GwHourMeanLines(GwScene s, float w)
    {
        LiveMesh m = s.HourMeans.M;
        GrhChart c = s.C4;
        float dash = Mathf.Max(1f, 8f * w), gap = Mathf.Max(.7f, 5.6f * w);
        m.Begin();
        GwDash(m, c.P(c.X0, s.RedMean, .2f), c.P(c.X1, s.RedMean, .2f), new Color(GrhRed.r, GrhRed.g, GrhRed.b, .95f), w, dash, gap);
        GwDash(m, c.P(c.X0, s.GoldMean, .2f), c.P(c.X1, s.GoldMean, .2f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .95f), w, dash, gap);
        m.End();
    }

    /// <summary>The eight hours up to log x = <paramref name="x"/>, thin: the six gold first, the squares' two red on top.</summary>
    void GwHourCurves(GwScene s, float x, float w)
    {
        LiveMesh m = s.HourCurves.M;
        int n = GrhData.HourLogX.Length;
        m.Begin();
        for (int pass = 0; pass < 2; pass++)
            for (int h = 0; h < s.RedRow.Length; h++)
            {
                if (s.RedRow[h] != (pass == 1)) continue;
                GwPlot(m, s.C4, GrhData.HourLogX, n, new GwSeries { S = GrhData.HourE, A = h * n, B = h * n, Scale = 1e-3 }, x,
                    s.RedRow[h] ? GrhRed : GrhGold, w * .7f, .1f);
            }

        m.End();
    }

    // ---- callouts and the verb ----------------------------------------------------------------------------------------------

    /// <summary>
    /// A point for exp:callgrh:wobble/PART (lifted toward the camera): tip, base, arrow:N (the head of arrow N at full length,
    /// the chain as it is now), disc (the rim at 45° up-left), ghost (the ghost arrow's head), cursor (the exact curve at
    /// gw.logx), chart:LOGX, band (the upper band edge at log X = 12), mirror:rho|half|turn|conj|ghost|ghostturn|ghostconj,
    /// schoen:LOGX, schoenband (the upper band at log x = 13), hours:H (hour H at its last drawn sample), hours:mean (the
    /// red mean line's right end). Unknown parts give the origin. ':' can't pass through the action (it is split there), so
    /// '=', '#', '_', '-' or the number straight after the name do the same: arrow=3, chart=12.5, mirror=rho, hours19.
    /// </summary>
    Vector3 GrhWobblePoint(string part)
    {
        Vector3 o = GrhWobbleOrigin, lift = Vector3.back * .1f, h = o + GwMirrorAt;
        GwPart(part, out string key, out string arg);
        bool num = double.TryParse(arg, NumberStyles.Float, CultureInfo.InvariantCulture, out double v);
        double[] zs = GwZeros(out int nz);
        double lx = Tw("gw.logx", GwLn2), k = GwDiscR / GrhData.Band;
        float yr = (float)(zs[0] * GwImScale), gx = (float)((GrhData.GhostBeta - .5) * GwReScale), mx = gx * Mathf.Clamp01(Tw("gw.mghost", 0f));
        switch (key)
        {
            case "tip": return GwChainPoint(-1) + lift;
            case "base": return o + lift;
            case "arrow": return GwChainPoint(num ? Mathf.Clamp((int)Math.Round(v), 1, nz) : 1) + lift;
            case "disc": return o + new Vector3(-1f, 1f, 0f) * (GwDiscR * .70710678f) + lift;
            case "ghost":
            {
                GwGhostZ(zs[0], lx, out double re, out double im);
                return o + new Vector3((float)(-im * k), (float)(re * k), 0f) + lift;
            }
            case "cursor": return GwChartPoint(lx) + lift;
            case "chart": return GwChartPoint(num ? v : lx) + lift;
            case "band": return (gw?.C1 ?? GwFrame(1, null)).P(12, GrhData.Band) + lift;
            case "mirror":
                return arg switch
                {
                    "rho" => h + new Vector3(mx, yr, 0f) + lift,
                    "half" => h + lift,
                    "turn" => h + new Vector3(-mx, -yr, 0f) + lift,
                    "conj" => h + new Vector3(mx, -yr, 0f) + lift,
                    "ghost" => h + new Vector3(gx, yr, 0f) + lift,
                    "ghostturn" => h + new Vector3(-gx, -yr, 0f) + lift,
                    "ghostconj" => h + new Vector3(gx, -yr, 0f) + lift,
                    _ => o,
                };
            case "schoen":
            {
                GrhChart c = gw?.C3 ?? GwFrame(3, null);
                double x = num ? v : Tw("gw.schoenx", 18.42f);
                return c.P(x, GwSample(GrhData.SchoenLogX, GrhData.SchoenR, 0, 1e-3, x)) + lift;
            }
            case "schoenband": return (gw?.C3 ?? GwFrame(3, null)).P(13, 1) + lift;
            case "hours":
            {
                GrhChart c = gw?.C4 ?? GwFrame(4, null);
                if (arg == "mean")
                {
                    GwHourMeans(out double red, out _);
                    return c.P(c.X1, red) + lift;
                }

                int row = num ? Array.IndexOf(GrhData.Hours, (int)Math.Round(v)) : -1, n = GrhData.HourLogX.Length;
                if (row < 0) return o;
                int i = Mathf.Clamp(GwIndex(GrhData.HourLogX, Tw("gw.hoursx", 18.42f)), 0, n - 1);
                return c.P(GrhData.HourLogX[i], GrhData.HourE[row * n + i] * 1e-3) + lift;
            }
            default: return o;
        }
    }

    /// <summary>exp:grh:wobbleflare:PART — a flare at a callout point (PART as for exp:callgrh:wobble/PART; the tip if none).</summary>
    bool GrhWobbleCommand(string verb, string[] args)
    {
        if (verb != "wobbleflare") return false;
        Flare(GrhWobblePoint(args == null || args.Length == 0 ? "tip" : string.Join(":", args)), 1.8f, 1.6f, 2);
        return true;
    }

    /// <summary>"arrow:3" → ("arrow", "3"); any of GwSeparators, or a number straight after the name, splits the same way.</summary>
    static void GwPart(string part, out string key, out string arg)
    {
        string p = (part ?? "").Trim().ToLowerInvariant();
        int k = p.IndexOfAny(GwSeparators);
        if (k >= 0)
        {
            key = p.Substring(0, k);
            arg = p.Substring(k + 1).Trim();
            return;
        }

        int d = 0;
        while (d < p.Length && !char.IsDigit(p[d])) d++;
        key = p.Substring(0, d);
        arg = p.Substring(d);
    }

    /// <summary>The chain's vertex after n arrows at full length (n &lt; 0: the tip as drawn, ⌊K⌋ arrows and the fraction), now.</summary>
    Vector3 GwChainPoint(int n)
    {
        double[] zs = GwZeros(out int nz);
        float kc = Mathf.Clamp(Tw("gw.k", 0f), 0f, nz), ghost = Mathf.Clamp01(Tw("gw.ghost", 0f));
        double lx = Tw("gw.logx", GwLn2), kk = GwDiscR / GrhData.Band, ax = 0, ay = 0;
        int whole = Mathf.Min((int)kc, nz);
        double frac = kc - whole;
        int count = n < 0 ? whole + (frac > 1e-6 && whole < nz ? 1 : 0) : Mathf.Min(n, nz);
        for (int j = 1; j <= count; j++)
        {
            GwArrow(zs, 2.0 / (.25 + zs[j - 1] * zs[j - 1]), j, lx, ghost, out double re, out double im);
            double sc = n >= 0 || j <= whole ? 1.0 : frac;
            ax -= im * sc * kk;
            ay += re * sc * kk;
        }

        return GrhWobbleOrigin + new Vector3((float)ax, (float)ay, 0f);
    }

    Vector3 GwChartPoint(double lx) => (gw?.C1 ?? GwFrame(1, null)).P(lx, GwExactAt(lx));

    // ---- drawing helpers (Gw-prefixed: the other grh worlds share this partial class) ------------------------------------------

    /// <summary>A curve through (xs[i], y.At(i)) up to x = <paramref name="xMax"/> (the last piece cut there), clipped to the frame.</summary>
    static void GwPlot(LiveMesh m, GrhChart c, float[] xs, int n, GwSeries y, double xMax, Color col, float lw, float lift)
    {
        double px = 0, py = 0;
        bool have = false;
        for (int i = 0; i < n; i++)
        {
            double x = xs[i], v = y.At(i);
            if (x > xMax)
            {
                if (have && x > px) GwClipSeg(m, c, px, py, xMax, py + (v - py) * (xMax - px) / (x - px), col, lw, lift);
                return;
            }

            if (have) GwClipSeg(m, c, px, py, x, v, col, lw, lift);
            px = x;
            py = v;
            have = true;
        }
    }

    /// <summary>The part of a chart segment inside the frame's y range (a curve leaving the frame vanishes, not flattens on its edge).</summary>
    static void GwClipSeg(LiveMesh m, GrhChart c, double x0, double y0, double x1, double y1, Color col, float lw, float lift)
    {
        double t0 = 0, t1 = 1, dy = y1 - y0;
        if (Math.Abs(dy) < 1e-12)
        {
            if (y0 < c.Y0 || y0 > c.Y1) return;
        }
        else
        {
            double ta = (c.Y0 - y0) / dy, tb = (c.Y1 - y0) / dy;
            if (ta > tb) (ta, tb) = (tb, ta);
            t0 = Math.Max(t0, ta);
            t1 = Math.Min(t1, tb);
            if (t0 >= t1) return;
        }

        double dx = x1 - x0;
        m.Seg(c.P(x0 + dx * t0, y0 + dy * t0, lift), c.P(x0 + dx * t1, y0 + dy * t1, lift), col, lw);
    }

    static void GwXTickMark(LiveMesh m, GrhChart c, double x, float w)
    {
        Vector3 p = c.P(x, c.Y0);
        m.Seg(p, p + Vector3.down * .8f, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f), w * .7f);
    }

    static void GwYTickMark(LiveMesh m, GrhChart c, double y, float w)
    {
        Vector3 p = c.P(c.X0, y);
        m.Seg(p, p + Vector3.left * .8f, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f), w * .7f);
    }

    static void GwHead(LiveMesh m, Vector3 tip, Vector3 dir, float len, Color col, float lw)
    {
        if (len <= 1e-3f) return;
        Vector3 side = new(-dir.y, dir.x, 0f), back = -dir * (len * .88f), sp = side * (len * .47f);
        m.Seg(tip, tip + back + sp, col, lw);
        m.Seg(tip, tip + back - sp, col, lw);
    }

    static void GwDash(LiveMesh m, Vector3 a, Vector3 b, Color col, float lw, float dash, float gap)
    {
        Vector3 d = b - a;
        float len = d.magnitude;
        if (len < 1e-4f) return;
        d /= len;
        for (float u = 0f; u < len; u += dash + gap) m.Seg(a + d * u, a + d * Mathf.Min(u + dash, len), col, lw);
    }

    /// <summary>A dashed arc about c from c + r0, turning counterclockwise by <paramref name="phi"/>.</summary>
    static void GwDashArc(LiveMesh m, Vector3 c, Vector3 r0, float phi, Color col, float lw, float dash, float gap)
    {
        float r = r0.magnitude;
        if (r < 1e-3f || phi < 1e-4f) return;
        float a0 = Mathf.Atan2(r0.y, r0.x), da = dash / r, ga = gap / r;
        for (float a = 0f; a < phi; a += da + ga)
        {
            float e = Mathf.Min(a + da, phi);
            int steps = Mathf.Max(1, Mathf.CeilToInt((e - a) * r / .35f));
            Vector3 prev = c + new Vector3(Mathf.Cos(a0 + a), Mathf.Sin(a0 + a), 0f) * r;
            for (int i = 1; i <= steps; i++)
            {
                float u = a0 + a + (e - a) * i / steps;
                Vector3 p = c + new Vector3(Mathf.Cos(u), Mathf.Sin(u), 0f) * r;
                m.Seg(prev, p, col, lw);
                prev = p;
            }
        }
    }

    static void GwRing(LiveMesh m, Vector3 c, float r, Color col, float lw, int n)
    {
        Vector3 prev = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= n; i++)
        {
            float a = i * 2f * Mathf.PI / n;
            Vector3 p = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            m.Seg(prev, p, col, lw);
            prev = p;
        }
    }

    /// <summary>A filled disc in the page (a fan of triangles).</summary>
    static void GwDot(LiveMesh m, Vector3 c, float r, Color col, int n = 18)
    {
        Vector3 prev = c + new Vector3(r, 0f, 0f);
        for (int i = 1; i <= n; i++)
        {
            float a = i * 2f * Mathf.PI / n;
            Vector3 p = c + new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0f);
            m.Quad(c, prev, p, p, col);
            prev = p;
        }
    }

    static Vector3 GwRot(Vector3 v, float a)
    {
        float c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector3(v.x * c - v.y * s, v.x * s + v.y * c, v.z);
    }

    /// <summary>Does the segment a–b cross the rectangle (in the page)? Liang–Barsky.</summary>
    static bool GwHits(Rect r, Vector3 a, Vector3 b)
    {
        float t0 = 0f, t1 = 1f, dx = b.x - a.x, dy = b.y - a.y;
        return GwClipT(-dx, a.x - r.xMin, ref t0, ref t1) && GwClipT(dx, r.xMax - a.x, ref t0, ref t1)
               && GwClipT(-dy, a.y - r.yMin, ref t0, ref t1) && GwClipT(dy, r.yMax - a.y, ref t0, ref t1);
    }

    static bool GwClipT(float p, float q, ref float t0, ref float t1)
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

    /// <summary>Does the circle of radius <paramref name="radius"/> about c pass through the rectangle?</summary>
    static bool GwCrosses(Rect r, Vector3 c, float radius)
    {
        float nx = Mathf.Clamp(c.x, r.xMin, r.xMax) - c.x, ny = Mathf.Clamp(c.y, r.yMin, r.yMax) - c.y;
        float fx = Mathf.Max(Mathf.Abs(c.x - r.xMin), Mathf.Abs(c.x - r.xMax)), fy = Mathf.Max(Mathf.Abs(c.y - r.yMin), Mathf.Abs(c.y - r.yMax));
        return nx * nx + ny * ny <= radius * radius && fx * fx + fy * fy >= radius * radius;
    }

    static int GwIndex(float[] xs, double x)
    {
        int lo = 0, hi = xs.Length - 1, best = -1;
        while (lo <= hi)
        {
            int mid = (lo + hi) >> 1;
            if (xs[mid] <= x)
            {
                best = mid;
                lo = mid + 1;
            }
            else hi = mid - 1;
        }

        return best;
    }

    /// <summary>Row <paramref name="off"/>… of a short series at x, linearly interpolated (clamped at the ends), times scale.</summary>
    static double GwSample(float[] xs, short[] ys, int off, double scale, double x)
    {
        int n = xs.Length, i = GwIndex(xs, x);
        if (i < 0) return ys[off] * scale;
        if (i >= n - 1) return ys[off + n - 1] * scale;
        double f = (x - xs[i]) / (xs[i + 1] - xs[i]);
        return (ys[off + i] + (ys[off + i + 1] - ys[off + i]) * f) * scale;
    }

    /// <summary>R(X), the wobble ÷ √X counted from the primes, at log X.</summary>
    static double GwExactAt(double lx) => GwSample(GrhData.WobbleLogX, GrhData.WobbleExact, 0, 1e-5, lx);

    static float GwRamp(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static ulong GwMix(ulong h, long v) => (h ^ (ulong)v) * 1099511628211UL;

    static long GwQ(double v, double step) => (long)Math.Round(v / step);
}
