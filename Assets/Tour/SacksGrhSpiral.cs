using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The Sacks spiral of the grh segments (exp:grh:spiral; grh1 and grh4 in docs/experiments/grh-script.md), in the plane of the
/// page at GrhSpiralOrigin O: every n ≤ 900 sits at radius Rs·√n (Rs = 0.95, so 28.5 at 900) and angle 2π√n, counter-clockwise
/// from +x, so the numbers up to X wind round √X times. Turn K runs from n = (K − 1)² to K² and ends on the +x axis at radius
/// Rs·K. Every prime power n ≤ X carries a needle out of the page (toward the camera) of its weight in the note's sum
/// S(X) = Σ_{n≤X} Λ(n)(X/n − 1) − X log X + (1 + γ)X, the weight X/n − 1 dying away to nothing at X. Parameters (exp:tw):
///   gp.x       1 … 900 (900): the dial X
///   gp.dots    0 … 1: every n ≤ 900 as a dot: primes gold, higher prime powers orange, composites grey-blue, 1 white; the
///              numbers past X dimmed to 22 %
///   gp.curve   0 … 1: the spiral path from n = 0 to X, thin and grey
///   gp.turns   0 … 1: the completed turns over the path, alternately white and pale blue; the turn numbers 1 … 10 just
///              outside the ends of the first ten; "√X turns:  N" (N = ⌊√X⌋) in gold outside the rim at angle 0
///   gp.needles 0 … 1: the needles grow (and fade in) to height gp.h · Λ(n)(1/n − 1/X) · 30: n = 2 at X = 900 is 10.4 units
///   gp.h       (1): the needles' scale
///   gp.hud     0 … 1: the sums in the top-right corner, exact in double from the prime powers ≤ X:
///              X; A = Σ Λ(n)(X/n − 1); M = X log X − (1 + γ)X; the rest R = A − M (that is S(X)) and R ÷ √X
///   gp.rh      0 … 1 (0): from ½ the corner adds "= log 2π + wobble" and "wobble = c √X", c = (R − log 2π)/√X: the
///              part the Riemann Hypothesis bounds by 0.0462 (the trivial zeros' sliver, under 10⁻⁶ once X ≥ 30, left in;
///              R ÷ √X itself is 0.065 at X = 900, almost all of it log 2π ÷ 30)
///   gp.lift    0 … 1: each completed turn K rises out of the page to height K · gp.ring while closing into the circle of its
///              mean radius Rs·(K − ½), so the turns become a tower of ⌊√X⌋ rings (a cone); the dots, needles and turn numbers
///              fade out; a note fades in above the tower
///   gp.ring    (1.1): the height between rings
/// Groups (exp:mute / exp:focus): "GRH spiral path", "GRH spiral turns" (with the turn numbers and the count), "GRH spiral
/// dots", "GRH spiral needles", "GRH spiral tower" (the note). Callouts: exp:callgrh:spiral/PART (GrhSpiralPoint).
/// </summary>
public partial class SacksSpiral
{
    const int GpMax = 900;                      // 30 turns
    const int GpTurnMax = 30;                   // √GpMax
    const float GpRs = .95f;                    // radius per unit of √n
    const int GpTurnLabels = 10;
    const float GpNumEm = .55f;                 // the turn numbers' em in world units (any frame)
    const float GpNumDy = .68f;                 // and their height above the axis
    const double GpEuler = 0.57721566490153286;
    const string GpGroup = "GRH spiral";

    static readonly Color GpOrange = new(1f, .6f, .25f);
    static readonly Color GpComposite = new(.5f, .55f, .7f);
    static readonly Color GpPale = new(.6f, .8f, 1f);
    static readonly Color GpPathGrey = new(.55f, .56f, .68f, .85f);
    static readonly string[] GpFormats = { "N0", "N1", "N2", "N3" };

    class GpScene
    {
        public Vector3 O;
        public Transform PathG, TurnG, DotG, NeedleG, TowerG;
        public LiveMesh Path, Turns, Needles;
        public MeshRenderer Dots;
        public Mesh DotMesh;
        public Color[] DotBase, DotCols;
        public readonly double[] Lam = new double[GpMax + 1];          // Λ(n): log p on the powers of p, 0 elsewhere
        public int[] PowN;                                             // the prime powers ≤ 900, ascending
        public double[] PowLog;
        public bool[] PowPrime;
        public Vector3[] PowBase;
        public TextBox[] Nums;
        public TextBox Count, Note;
        public string[] CountText;
        // the labels' last written alpha and shown state: 0 … 9 the turn numbers, 10 the count, 11 the note
        public readonly float[] LabelA = new float[GpTurnLabels + 2];
        public readonly bool[] LabelOn = new bool[GpTurnLabels + 2];
        // the renderers' last alpha and shown state: path, turns, dots, needles
        public readonly float[] MeshA = { -1f, -1f, -1f, -1f };
        public readonly bool[] MeshOn = { true, true, true, true };
        // what each mesh was last built for (quantized parameters)
        public (int x, int w) PathSig = (-1, -1);
        public (int k, int lift, int ring, int w) TurnSig = (-1, -1, -1, -1);
        public (int x, int grow, int h, int w) NeedleSig = (-1, -1, -1, -1);
        public int DotSig = -1, CountSig = -1;
        public Vector3 NotePos;
        public float NoteMargin;
        // the corner readout
        public double HudX = -1;
        public int HudMode = -1;
        public bool HudTall, HudShown;
        public int CountMode = -1; // where the turn count sits: 0 right of the rim, 1 under it (a 9:16 frame)
        public string HudText = "";
        // the state as drawn, for the callouts
        public double X = GpMax;
        public int Turns0 = GpTurnMax;
        public float Lift, Ring = 1.1f, H = 1f, Grow;

        public bool Alive => PathG != null && TurnG != null && DotG != null && NeedleG != null && TowerG != null;
    }

    GpScene grhSpiral;

    /// <summary>The point at u = √n on the flat spiral (n need not be whole).</summary>
    static Vector3 GpAt(Vector3 o, double u)
    {
        double a = 2.0 * Math.PI * u, r = GpRs * u;
        return o + new Vector3((float)(r * Math.Cos(a)), (float)(r * Math.Sin(a)), 0f);
    }

    /// <summary>The point at u (K − 1 ≤ u ≤ K) of turn K, lifted by <paramref name="lift"/>: its radius eased from the spiral's
    /// Rs·u to the turn's mean radius Rs·(K − ½) at the same angle, and raised out of the page to lift · K · ring.</summary>
    static Vector3 GpRingPoint(Vector3 o, int k, double u, float lift, float ring)
    {
        double a = 2.0 * Math.PI * u, r = GpRs * (u + (k - .5 - u) * lift);
        return o + new Vector3((float)(r * Math.Cos(a)), (float)(r * Math.Sin(a)), -k * ring * lift);
    }

    /// <summary>Samples on turn K: at least 24, and about one per 0.9 units of its length.</summary>
    static int GpSamples(int k) => Mathf.Clamp(Mathf.CeilToInt(2f * Mathf.PI * GpRs * k / .9f), 24, 240);

    /// <summary>A number for the corner readout: grouped by spaces (GrhNum), a true minus, never "−0".</summary>
    static string GpFmt(double v, int decimals)
    {
        double r = Math.Round(v, decimals, MidpointRounding.AwayFromZero);
        if (r == 0) r = 0; // drops the sign of −0
        return GrhNum(r, GpFormats[decimals]).Replace('-', '−');
    }

    /// <summary>exp:grh:spiral: build the spiral (its numbers, path, turns, needles and labels) and start its frame loop.</summary>
    void GrhSpiralInit()
    {
        ClearTweens("gp.");
        // a second set-up replaces the first: its groups go, with their meshes (LiveMesh and the point cloud own theirs)
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (!g.name.StartsWith(GpGroup)) continue;
            foreach (MeshFilter mf in g.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null) Destroy(mf.sharedMesh);
            Destroy(g.gameObject);
        }

        GpScene s = new() { O = GrhSpiralOrigin };
        grhSpiral = s;
        s.PathG = ExpGroup(GpGroup + " path").transform;
        s.TurnG = ExpGroup(GpGroup + " turns").transform;
        s.DotG = ExpGroup(GpGroup + " dots").transform;
        s.NeedleG = ExpGroup(GpGroup + " needles").transform;
        s.TowerG = ExpGroup(GpGroup + " tower").transform;

        // Λ(n) and the prime powers
        ExpEnsureSieve(GpMax + 1);
        List<int> pn = new();
        for (int p = 2; p <= GpMax; p++)
        {
            if (!ExpPrime(p)) continue;
            double lp = Math.Log(p);
            for (long q = p; q <= GpMax; q *= p) s.Lam[q] = lp;
        }

        for (int n = 2; n <= GpMax; n++) if (s.Lam[n] > 0) pn.Add(n);
        int np = pn.Count;
        s.PowN = pn.ToArray();
        s.PowLog = new double[np];
        s.PowPrime = new bool[np];
        s.PowBase = new Vector3[np];
        for (int i = 0; i < np; i++)
        {
            s.PowLog[i] = s.Lam[s.PowN[i]];
            s.PowPrime[i] = ExpPrime(s.PowN[i]);
            s.PowBase[i] = GpAt(s.O, Math.Sqrt(s.PowN[i]));
        }

        // the numbers: one point cloud, recoloured when ⌊X⌋ changes (the ones past X dim)
        List<Vector3> pts = new(GpMax);
        List<Color> cols = new(GpMax);
        List<float> sizes = new(GpMax);
        s.DotBase = new Color[GpMax];
        for (int n = 1; n <= GpMax; n++)
        {
            bool prime = ExpPrime(n), power = !prime && s.Lam[n] > 0;
            Color c = n == 1 ? Color.white : prime ? GrhGold : power ? GpOrange : GpComposite;
            pts.Add(GpAt(s.O, Math.Sqrt(n)));
            cols.Add(c);
            sizes.Add(n == 1 ? .15f : prime ? .36f : power ? .3f : .17f);
            s.DotBase[n - 1] = c;
        }

        s.DotCols = new Color[GpMax * 6]; // ExpPointCloud: six vertices per point, in order
        s.Path = new LiveMesh(s.PathG, "spiral path", Factory.NoGlow, -10);
        s.Turns = new LiveMesh(s.TurnG, "turns", Factory.SoftGlowIntensity, -9);
        s.Dots = ExpPointCloud(s.DotG, "numbers", pts, cols, sizes, Factory.SoftGlowIntensity);
        s.Dots.sortingOrder = -8;
        s.DotMesh = s.Dots.GetComponent<MeshFilter>().sharedMesh;
        s.Needles = new LiveMesh(s.NeedleG, "needles", Factory.SoftGlowIntensity, -7);

        // the turn numbers: a ruler along the +x axis, where every turn ends. Number K sits just past the end of turn K, a
        // little above the axis in the gap between the lines leaving the axis at radii Rs·K and Rs·(K + 1); the needles of
        // the squares K² stand between the numbers like posts (above the axis no other needle reaches them from about
        // el 45 up, below it the squares' dots would crowd them). The gap is one turn (0.95) wide, so their size is fixed
        // in the world, not boosted in a tall frame; the single digits sit a little right of the middle, where the squares'
        // needles, leaning outward in perspective, leave them room.
        s.Nums = new TextBox[GpTurnLabels];
        for (int k = 1; k <= GpTurnLabels; k++)
        {
            float x = .5f * (GpCrossUp(k, GpNumDy) + GpCrossUp(k + 1, GpNumDy)) + (k < 10 ? .08f : 0f);
            TextBox t = ExpLabelWide(s.TurnG, k.ToString(CultureInfo.InvariantCulture), s.O + new Vector3(x, GpNumDy, -.02f),
                GpNumEm * 10f / LabelBoost, k % 2 == 1 ? Color.white : GpPale);
            t.name = "turn number " + k;
            Outline(t.TextField);
            s.Nums[k - 1] = t;
        }

        // the count of whole turns, outside the rim at angle 0
        s.CountText = new string[GpTurnMax + 1];
        for (int k = 0; k <= GpTurnMax; k++) s.CountText[k] = "√X turns:  " + k.ToString(CultureInfo.InvariantCulture);
        s.Count = ExpLabelWide(s.TurnG, s.CountText[GpTurnMax], s.O + new Vector3(GpRs * GpTurnMax + 1.4f, 0f, -.1f), 22f, GrhGold,
            TextAlignmentOptions.Left);
        s.Count.name = "turn count";
        Outline(s.Count.TextField);

        // the note above the tower (placed every frame from the tower's top: its centre this far above the top ring's far
        // side, so that from el 25 to 50 its lower edge clears the ring)
        s.Note = ExpLabelWide(s.TowerG, "√X rings, one per turn:\n<size=75%>a picture of the count, not of the lifts</size>", s.O, 28f,
            Color.white);
        s.Note.name = "tower note";
        Outline(s.Note.TextField);
        s.NoteMargin = 1f + 3f * LabelBoost;
        for (int i = 0; i < s.LabelA.Length; i++)
        {
            s.LabelA[i] = -1f;
            s.LabelOn[i] = true;
        }

        StartCoroutine(GrhSpiralLoop(s));
    }

    /// <summary>Where the spiral leaving the +x axis at radius Rs·K (K ≤ u ≤ K + ¼) crosses the line y = dy: its x, from O.</summary>
    static float GpCrossUp(int k, float dy)
    {
        double lo = k, hi = k + .25;
        for (int i = 0; i < 40; i++)
        {
            double mid = .5 * (lo + hi), y = GpRs * mid * Math.Sin(2.0 * Math.PI * mid);
            if (y < dy) lo = mid;
            else hi = mid;
        }

        double u = .5 * (lo + hi);
        return (float)(GpRs * u * Math.Cos(2.0 * Math.PI * u));
    }

    bool GrhSpiralCommand(string verb, string[] args) => false;

    IEnumerator GrhSpiralLoop(GpScene s)
    {
        while (s == grhSpiral && s.Alive)
        {
            GpUpdate(s);
            yield return null;
        }

        if (s.HudShown) Hud(1, "", Color.white);
    }

    void GpUpdate(GpScene s)
    {
        // every key, every frame (a key first read late would jump on its first tween)
        float xT = Tw("gp.x", GpMax), dots = Tw("gp.dots", 0f), curve = Tw("gp.curve", 0f), turns = Tw("gp.turns", 0f);
        float grow = Tw("gp.needles", 0f), h = Tw("gp.h", 1f), hud = Tw("gp.hud", 0f), rh = Tw("gp.rh", 0f);
        float lift = Tw("gp.lift", 0f), ring = Tw("gp.ring", 1.1f);
        dots = Mathf.Clamp01(dots);
        curve = Mathf.Clamp01(curve);
        turns = Mathf.Clamp01(turns);
        grow = Mathf.Clamp01(grow);
        hud = Mathf.Clamp01(hud);
        lift = Mathf.Clamp01(lift);
        h = Mathf.Max(0f, h);
        ring = Mathf.Max(0f, ring);
        // the dial, snapped to a whole number when a tween stops a hair short of it (so 900 makes its 30 turns)
        double X = Mathf.Clamp(xT, 1f, GpMax);
        if (Math.Abs(X - Math.Round(X)) < 1e-3) X = Math.Round(X);
        int lit = (int)Math.Floor(X), kc = Math.Min(GpTurnMax, (int)Math.Floor(Math.Sqrt(X) + 1e-9));
        s.X = X;
        s.Turns0 = kc;
        s.Lift = lift;
        s.Ring = ring;
        s.H = h;
        s.Grow = grow;

        GpHud(s, X, hud, rh >= .5f ? 1 : 0);

        // the camera: line widths follow the zoom a little, in steps of 4 % (so a moving camera rebuilds now and then, not
        // every frame); the turn numbers, a fixed 0.55 units tall to fit their gaps, show only where they can be read: an
        // em of 14 pixels or more on a 1080-pixel short side (the close-ups), none below 10 (any view of the whole spiral)
        Camera cam = Camera.main;
        float dist = cam != null ? Vector3.Distance(cam.transform.position, s.O) : 100f;
        int wq = Mathf.RoundToInt(Mathf.Log(Mathf.Clamp(dist * .0019f, .02f, 2f)) * 25f);
        int nq = Mathf.RoundToInt(Mathf.Log(Mathf.Clamp(dist * .0024f, .1f, .4f)) * 25f);
        float w = Mathf.Exp(wq / 25f), wn = Mathf.Exp(nq / 25f), legible = 1f;
        if (cam != null)
        {
            float shortSide = 2f * dist * Mathf.Tan(cam.fieldOfView * .5f * Mathf.Deg2Rad) * Mathf.Min(1f, cam.aspect);
            legible = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(10f, 14f, GpNumEm * 1080f / Mathf.Max(.01f, shortSide)));
        }

        // fades (no rebuild): the renderers' tint, the labels' alpha
        float stay = 1f - lift;
        GpFade(s, 0, s.Path.Renderer, curve);
        GpFade(s, 1, s.Turns.Renderer, turns);
        GpFade(s, 2, s.Dots, dots * stay);
        GpFade(s, 3, s.Needles.Renderer, Mathf.Clamp01(grow * 4f) * stay);
        for (int k = 1; k <= GpTurnLabels; k++) GpLabel(s, k - 1, s.Nums[k - 1], k <= kc ? turns * stay * legible : 0f);
        GpLabel(s, GpTurnLabels, s.Count, turns);
        int cm = Tall ? 1 : 0;
        if (cm != s.CountMode)
        {
            // in a 9:16 frame the rim's right side is the frame's edge: the count goes under the rim instead
            s.CountMode = cm;
            s.Count.Alignment = cm == 1 ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;
            s.Count.transform.position = s.O + (cm == 1 ? new Vector3(0f, -(GpRs * GpTurnMax + 2.6f), -.1f) : new Vector3(GpRs * GpTurnMax + 1.4f, 0f, -.1f));
        }

        GpLabel(s, GpTurnLabels + 1, s.Note, lift);
        if (kc != s.CountSig)
        {
            s.CountSig = kc;
            s.Count.TextField.text = s.CountText[kc];
        }

        // the note rides above the far side of the top ring
        double uFar = kc - .75; // angle π/2: the far side (+y), which a low camera sees highest
        Vector3 note = s.O + new Vector3(0f, GpRs * (float)(uFar + (kc - .5 - uFar) * lift), 0f) + Vector3.back * (lift * kc * ring + s.NoteMargin);
        if (note != s.NotePos)
        {
            s.NotePos = note;
            s.Note.transform.position = note;
        }

        // the numbers past X dim
        if (lit != s.DotSig)
        {
            s.DotSig = lit;
            for (int n = 1; n <= GpMax; n++)
            {
                Color c = s.DotBase[n - 1];
                if (n > lit) c.a = .22f;
                int v = (n - 1) * 6;
                for (int j = 0; j < 6; j++) s.DotCols[v + j] = c;
            }

            s.DotMesh.colors = s.DotCols;
        }

        int xq = (int)Math.Round(X * 256.0);

        var pathSig = (xq, wq);
        if (pathSig != s.PathSig)
        {
            s.PathSig = pathSig;
            GpBuildPath(s, X, w * .75f);
        }

        var turnSig = (kc, Mathf.RoundToInt(lift * 4096f), Mathf.RoundToInt(ring * 1024f), wq);
        if (turnSig != s.TurnSig)
        {
            s.TurnSig = turnSig;
            GpBuildTurns(s, kc, lift, ring, w * 1.1f);
        }

        var needleSig = (xq, Mathf.RoundToInt(grow * 4096f), Mathf.RoundToInt(h * 1024f), nq);
        if (needleSig != s.NeedleSig)
        {
            s.NeedleSig = needleSig;
            GpBuildNeedles(s, X, grow, h, wn);
        }
    }

    /// <summary>The spiral path from n = 0 to X.</summary>
    static void GpBuildPath(GpScene s, double x, float w)
    {
        LiveMesh m = s.Path;
        m.Begin();
        double top = Math.Sqrt(x);
        Vector3 prev = s.O;
        for (int k = 1; k <= GpTurnMax && k - 1 < top; k++)
        {
            int ns = GpSamples(k);
            for (int j = 1; j <= ns; j++)
            {
                double u = k - 1 + (double)j / ns;
                bool end = u >= top;
                Vector3 p = GpAt(s.O, end ? top : u);
                m.Seg(prev, p, GpPathGrey, w);
                prev = p;
                if (end) break;
            }
        }

        m.End();
    }

    /// <summary>The completed turns 1 … K, alternately white and pale blue, lifted into rings by <paramref name="lift"/>.</summary>
    static void GpBuildTurns(GpScene s, int kc, float lift, float ring, float w)
    {
        LiveMesh m = s.Turns;
        m.Begin();
        for (int k = 1; k <= kc; k++)
        {
            Color c = k % 2 == 1 ? Color.white : GpPale;
            int ns = GpSamples(k);
            Vector3 prev = GpRingPoint(s.O, k, k - 1, lift, ring);
            for (int j = 1; j <= ns; j++)
            {
                Vector3 p = GpRingPoint(s.O, k, k - 1 + (double)j / ns, lift, ring);
                m.Seg(prev, p, c, w);
                prev = p;
            }
        }

        m.End();
    }

    /// <summary>A needle out of the page on every prime power n ≤ X: a soft shaft and a short bright cap.</summary>
    static void GpBuildNeedles(GpScene s, double x, float grow, float h, float w)
    {
        LiveMesh m = s.Needles;
        m.Begin();
        double scale = grow * h * 30.0, invX = 1.0 / x;
        for (int i = 0; i < s.PowN.Length && s.PowN[i] <= x && scale > 0; i++)
        {
            float height = (float)(scale * s.PowLog[i] * (1.0 / s.PowN[i] - invX));
            if (height < 1e-3f) continue;
            Color c = s.PowPrime[i] ? GrhGold : GpOrange;
            float cap = Mathf.Min(height * .5f, w * 1.6f);
            Vector3 b = s.PowBase[i], t = b + Vector3.back * height, under = t - Vector3.back * cap;
            m.Seg(b, under, c, w);
            m.Seg(under, t, Color.Lerp(c, Color.white, .6f), w * 1.5f);
        }

        m.End();
    }

    /// <summary>Fade renderer <paramref name="i"/> (path, turns, dots, needles) by its tint; switched off while invisible.</summary>
    static void GpFade(GpScene s, int i, Renderer r, float a)
    {
        bool on = a > .005f;
        if (on != s.MeshOn[i])
        {
            s.MeshOn[i] = on;
            r.gameObject.SetActive(on);
        }

        if (on && Mathf.Abs(a - s.MeshA[i]) > .001f)
        {
            s.MeshA[i] = a;
            Factory.SetColor(r, new Color(1f, 1f, 1f, a));
        }
    }

    /// <summary>Fade label <paramref name="i"/>; written only when its alpha moves, so a mute or a focus on it holds.</summary>
    static void GpLabel(GpScene s, int i, TextBox t, float a)
    {
        bool on = a > .01f;
        if (on != s.LabelOn[i])
        {
            s.LabelOn[i] = on;
            t.gameObject.SetActive(on);
        }

        if (on && Mathf.Abs(a - s.LabelA[i]) > .002f)
        {
            s.LabelA[i] = a;
            t.TextField.alpha = a;
        }
    }

    /// <summary>The note's sum, its main term and the wobble in the top-right corner (built again only when X moves).</summary>
    static void GpHud(GpScene s, double x, float hud, int mode)
    {
        if (hud <= .01f)
        {
            if (s.HudShown) Hud(1, "", Color.white);
            s.HudShown = false;
            return;
        }

        if (x != s.HudX || mode != s.HudMode || Tall != s.HudTall)
        {
            s.HudX = x;
            s.HudMode = mode;
            s.HudTall = Tall;
            double a = 0;
            for (int i = 0; i < s.PowN.Length && s.PowN[i] <= x; i++) a += s.PowLog[i] * (x / s.PowN[i] - 1.0);
            double main = x * Math.Log(x) - (1.0 + GpEuler) * x, wob = a - main, rt = Math.Sqrt(x);
            string text = "X = " + GpFmt(x, Math.Abs(x - Math.Round(x)) < 1e-9 ? 0 : 1)
                + "\nΣ Λ(n)(X/n − 1) = " + GpFmt(a, 1)
                + "\nX log X − (1 + γ<sub>E</sub>)X = " + GpFmt(main, 1)
                + "\nthe rest = " + GpFmt(wob, 2) + " = " + GpFmt(wob / rt, 3) + " √X";
            if (mode == 1)
            {
                double c = (wob - Math.Log(2.0 * Math.PI)) / rt, cr = Math.Round(c, 3, MidpointRounding.AwayFromZero);
                text += "\n= log 2π + wobble\nwobble = " + (cr < 0 ? "−" : "") + GpFmt(Math.Abs(c), 3) + " √X";
            }

            // the corner is 480 pixels wide in a tall frame: the longest line fits at 70 %
            s.HudText = Tall ? "<size=70%>" + text + "</size>" : text;
        }

        Hud(1, s.HudText, new Color(1f, 1f, 1f, hud));
        s.HudShown = true;
    }

    /// <summary>
    /// A point of the spiral for a callout (exp:callgrh:spiral/PART), as drawn now and lifted a little toward the camera:
    /// n:N the dot of N (its needle's base) · needle:N the top of N's needle · turn:K the end of turn K (n = K²) on the spiral,
    /// or on its ring while gp.lift &gt; 0 · ring:K ring K fully lifted (gp.lift = 1), at angle 0 · x the spiral at n = X ·
    /// centre. The number may follow its word after ':', '=', '/', '_', '@', '#', ',' or nothing ("n=97", "n97", "n/97"):
    /// an action splits at ':', so write "spiral/n=97" in exp:callgrh. Anything else: the origin.
    /// </summary>
    Vector3 GrhSpiralPoint(string part)
    {
        GpScene s = grhSpiral;
        Vector3 o = s != null ? s.O : GrhSpiralOrigin, up = Vector3.back * .1f;
        if (string.IsNullOrEmpty(part)) return o;
        string p = part.Trim().ToLowerInvariant();
        int i = 0;
        while (i < p.Length && char.IsLetter(p[i])) i++;
        string kind = p.Substring(0, i);
        while (i < p.Length && ":=/_@#, ".IndexOf(p[i]) >= 0) i++;
        bool has = int.TryParse(p.Substring(i), NumberStyles.Integer, CultureInfo.InvariantCulture, out int num);
        double x = s != null ? s.X : GpMax;
        float lift = s != null ? s.Lift : 0f, ring = s != null ? s.Ring : 1.1f;
        switch (kind)
        {
            case "centre":
            case "center":
                return o + up;
            case "x":
                return GpAt(o, Math.Sqrt(x)) + up;
            case "n" when has && num >= 1 && num <= GpMax:
                return GpAt(o, Math.Sqrt(num)) + up;
            case "needle" when has && num >= 1 && num <= GpMax:
            {
                float height = 0f;
                if (s != null && num >= 2 && num <= x && s.Lam[num] > 0)
                    height = (float)(s.Grow * s.H * 30.0 * s.Lam[num] * (1.0 / num - 1.0 / x));
                return GpAt(o, Math.Sqrt(num)) + Vector3.back * Mathf.Max(0f, height) + up;
            }
            case "turn" when has && num >= 1 && num <= GpTurnMax:
            {
                int kc = s != null ? s.Turns0 : GpTurnMax;
                return (lift > 0f && num <= kc ? GpRingPoint(o, num, num, lift, ring) : GpAt(o, num)) + up;
            }
            case "ring" when has && num >= 1 && num <= GpTurnMax:
                return GpRingPoint(o, num, num, 1f, ring) + up;
            default:
                return o;
        }
    }
}
