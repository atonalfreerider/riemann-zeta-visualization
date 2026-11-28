using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The gap (exp:grh:gap): the critical strip 0 &lt; Re s &lt; 1 as a map of what is known and what is not, tied to how far
/// the primes can stray. It is the picture the man-versus-machine segments come back to: the tour's chapter "A Wall at
/// Seven Eighths" leaves the band from ½ to ⅞ open ("where the hypothesis still lives"); a zero at real part β would let
/// π(x) stray from li(x) by about x^β; each claimed proof sweeps the band shut in its own way.
///   the strip: Re s from 0 to 1 across (x = (σ − ½)·GgW), heights up the page (the first zeros to scale, 52 units of t)
///   gg.panel   0 … 1: the strip's edges, the line Re s = ½ (gold), the Re s ticks and the title
///   gg.zeros   0 … 1: the first ten zeros on the line, and "every zero found so far is on the line"
///   gg.wall    0 … 1: the walls at ⅛ and ⅞ (the tour's 2026 claim) with the cleared margins beyond them, and Re s = 1
///   gg.gap     0 … 1: the open band between ½ and the edge, and its mirror (red); "the gap: where the hypothesis still lives"
///   gg.edge    (0.875): the gap's outer edge, the wall
///   gg.ghost   0 … 1: a hypothetical zero at β (gg.beta, 0.75) and its mirror at 1 − β, red and hollow, with its cost to the primes,
///              at height gg.gt (34.5); a zero on the line at that height fades as the ghost comes in (moved, not added)
///   gg.exp     0 … 1: under the strip, bars for x^θ at x = 10⁸ (θ = ½, ⅔, ¾, ⅞): how far π(x) could stray if the last zero
///              sat at Re s = θ (log scale: a bar's length is log₁₀ x^θ − 3)
///   gg.lift    (1: off): Alpöge's note: everything right of this real part is claimed clear (sweep it ⅞ → ⅔ → ½);
///              gg.liftv 0 … 1 its line and labels
///   gg.a       (−1: off): Masullo's strip: half-width a around ½ (in units of Re s); what lies outside it is claimed clear;
///              gg.av 0 … 1 its band and label
/// Whatever a claim clears turns from red ("open") to grey with a dashed edge ("closed, if the claim holds").
/// Callouts: exp:callgrh:gap/PART with PART = line, wall, edge, ghost, lift, strip, bar=THETA (e.g. bar=0.75), top.
/// </summary>
public partial class SacksSpiral
{
    class GgScene
    {
        public Transform Root;
        public LiveMesh Mesh, Fill;
        public TextBox Title, Half, Zeros, Wall, Gap, Ghost, ExpTitle, Lift, Strip;
        public TextBox[] Ticks, Bars;
        public string Sig = "";
    }

    GgScene gg;
    // the strip: Re s from 0 to 1 over GgW units, heights from GgY0 (t = 0) to GgY1 (t = 52)
    // wide and squat, so a 9:16 frame's square-ish band between the board and the captions holds it large
    const float GgW = 40f, GgY0 = -6f, GgY1 = 26f, GgT1 = 52f;
    static readonly float[] GgThetas = { .5f, 2f / 3f, .75f, .875f };
    static readonly string[] GgThetaNames = { "½", "⅔", "¾", "⅞" };
    static readonly string[] GgBarText =
        { "10<sup><size=150%>4</size></sup>", "2·10<sup><size=150%>5</size></sup>", "10<sup><size=150%>6</size></sup>", "10<sup><size=150%>7</size></sup>" };

    public Vector3 GrhGapOrigin => Center + new Vector3(59500f, 800f, 0f);

    static float GgX(float sigma) => (sigma - .5f) * GgW;
    static float GgY(double t) => GgY0 + (float)(t / GgT1) * (GgY1 - GgY0);
    static float GgBarLen(float theta) => (8f * theta - 3f) * 1.9f;

    void GrhGapInit()
    {
        ClearTweens("gg.");
        Transform old = ExpRoot().Find("GRH gap");
        if (old != null) Destroy(old.gameObject);
        gg = new GgScene { Root = ExpGroup("GRH gap").transform };
        gg.Fill = new LiveMesh(gg.Root, "gap fill", Factory.SoftGlowIntensity, -9);
        gg.Mesh = new LiveMesh(gg.Root, "gap lines", Factory.GlowIntensity, -7);
        Vector3 o = GrhGapOrigin;
        gg.Title = ExpLabelWide(gg.Root, "the critical strip:  0 < Re s < 1", o + new Vector3(0f, GgY1 + 9.2f, -.2f), 22f, Color.white);
        // the labels each keep to a clear cell: "Re s = ½" left of the line's top, the claims' labels right of it
        gg.Half = ExpLabelWide(gg.Root, "Re s = ½", o + new Vector3(-.6f, GgY1 + 1.8f, -.2f), 19f, GrhGold, TextAlignmentOptions.Right);
        gg.Zeros = ExpLabelWide(gg.Root, "every zero\nfound so far\nsits on the line", o + new Vector3(GgX(.5f) - 1.2f, GgY(6.5), -.2f), 15f,
            GrhGold, TextAlignmentOptions.Right);
        gg.Wall = ExpLabelWide(gg.Root, "a claimed wall at ⅛ and ⅞  (Oct 2026: AI-generated,\nmachine-checked, not yet reviewed by people)",
            o + new Vector3(0f, GgY1 + 5.4f, -.2f), 15f, new Color(.75f, .93f, .9f));
        // low in the band, between the line and the wall (the claims' labels take the top)
        gg.Gap = ExpLabelWide(gg.Root, "the gap:\nwhere the\nhypothesis\nstill lives", o + new Vector3(GgX(.535f), GgY(31), -.2f), 15f, GrhRed,
            TextAlignmentOptions.Left);
        gg.Ghost = ExpLabelWide(gg.Root, "", o, 13f, GrhRed);
        gg.ExpTitle = ExpLabelWide(gg.Root, "if the last zero sat at Re s = θ, π(x) − li(x) could grow\nlike x<sup><size=150%>θ</size></sup> (up to slower factors):  at x = 10<sup><size=150%>8</size></sup>",
            o + new Vector3(0f, GgY0 - 5.4f, -.2f), 14f, Color.white);
        gg.Lift = ExpLabelWide(gg.Root, "", o, 15f, GrhViolet, TextAlignmentOptions.Left);
        gg.Strip = ExpLabelWide(gg.Root, "Masullo's strip", o + new Vector3(GgX(.535f), GgY(3.2), -.2f), 15f, GrhCyan, TextAlignmentOptions.Left);
        gg.Ticks = new TextBox[7];
        string[] tickText = { "0", "⅛", "½", "⅔", "¾", "⅞", "1" };
        float[] tickAt = { 0f, .125f, .5f, 2f / 3f, .75f, .875f, 1f };
        for (int i = 0; i < tickText.Length; i++)
            gg.Ticks[i] = ExpLabelWide(gg.Root, tickText[i], o + new Vector3(GgX(tickAt[i]), GgY0 - 2f, -.2f), 16f, GrhAxis);
        gg.Bars = new TextBox[GgThetas.Length];
        for (int i = 0; i < GgThetas.Length; i++)
        {
            // each value under its bar; ⅔'s bar stands only 3.3 units from ¾'s, so its label drops a row, under the level of ¾'s
            bool low = i == 1;
            float y = low ? GgY0 - 9f - GgBarLen(.75f) - 1.6f - 2.5f : GgY0 - 9f - GgBarLen(GgThetas[i]) - 1.6f;
            gg.Bars[i] = ExpLabelWide(gg.Root, GgBarText[i], o + new Vector3(GgX(GgThetas[i]), y, -.2f), 15f, Color.white);
        }
        StartCoroutine(GrhGapLoop(gg));
    }

    IEnumerator GrhGapLoop(GgScene s)
    {
        while (s == gg && s.Root != null)
        {
            float panel = Mathf.Clamp01(Tw("gg.panel", 0f)), zeros = Mathf.Clamp01(Tw("gg.zeros", 0f)), wall = Mathf.Clamp01(Tw("gg.wall", 0f));
            float gap = Mathf.Clamp01(Tw("gg.gap", 0f)), edge = Mathf.Clamp(Tw("gg.edge", .875f), .5f, 1f), ghost = Mathf.Clamp01(Tw("gg.ghost", 0f));
            float beta = Mathf.Clamp(Tw("gg.beta", .75f), .5f, 1f), exp = Mathf.Clamp01(Tw("gg.exp", 0f)), gt = Tw("gg.gt", 34.5f);
            float lift = Mathf.Clamp(Tw("gg.lift", 1f), .5f, 1f), liftv = Mathf.Clamp01(Tw("gg.liftv", 0f));
            float closedAll = Mathf.Clamp01(Tw("gg.closed", 0f)), liftMid = Tw("gg.liftmid", 0f), verified = Tw("gg.verified", 0f);
            float a = Tw("gg.a", -1f), av = Mathf.Clamp01(Tw("gg.av", 0f));
            Camera cam = Camera.main;
            float dist = cam != null ? Vector3.Distance(cam.transform.position, GrhGapOrigin) : 100f;
            float w = Mathf.Clamp(dist * .0019f, .04f, 1.2f);
            string sig = $"{panel:F3}|{zeros:F3}|{wall:F3}|{gap:F3}|{edge:F4}|{ghost:F3}|{beta:F3}|{exp:F3}|{lift:F4}|{liftv:F3}|{a:F4}|{av:F3}|{w:F3}|{gt:F2}|{closedAll:F3}|{liftMid:F1}|{verified:F1}";
            if (sig != s.Sig)
            {
                s.Sig = sig;
                GgDraw(s, panel, zeros, wall, gap, edge, ghost, beta, exp, lift, liftv, a, av, w, gt, closedAll, liftMid, verified);
            }

            yield return null;
        }
    }

    /// <summary>Is a zero at real part σ (≥ ½) claimed impossible by the sweeps as they stand?</summary>
    static bool GgCleared(float sigma, float lift, float liftv, float a, float av) =>
        (liftv > .01f && sigma > lift + 1e-4f) || (av > .01f && a >= 0f && sigma - .5f > a + 1e-4f);

    void GgDraw(GgScene s, float panel, float zeros, float wall, float gap, float edge, float ghost, float beta, float exp, float lift,
        float liftv, float a, float av, float w, float gt = 34.5f, float closedAll = 0f, float liftMid = 0f, float verified = 0f)
    {
        Vector3 o = GrhGapOrigin;
        Vector3 P(float sigma, float y, float z = 0f) => o + new Vector3(GgX(sigma), y, z);

        // fills: the cleared margins beyond the walls, the gap (open: red; claimed closed: grey), Masullo's strip
        s.Fill.Begin();
        Color cleared = new(.35f, .91f, .85f, .10f * wall);
        s.Fill.Quad(P(edge, GgY0, .05f), P(1f, GgY0, .05f), P(1f, GgY1, .05f), P(edge, GgY1, .05f), cleared);
        s.Fill.Quad(P(0f, GgY0, .05f), P(1f - edge, GgY0, .05f), P(1f - edge, GgY1, .05f), P(0f, GgY1, .05f), cleared);
        // the gap in slices of Re s, each open or closed by the sweeps
        const int slices = 48;
        for (int i = 0; i < slices; i++)
        {
            float s0 = .5f + (edge - .5f) * i / slices, s1 = .5f + (edge - .5f) * (i + 1) / slices, mid = .5f * (s0 + s1);
            // gg.closed greys the whole band at once (a world where the gap is closed: a finite field)
            bool closed = closedAll > .5f || GgCleared(mid, lift, liftv, a, av);
            Color c = closed ? new Color(.55f, .56f, .62f, .13f * gap) : new Color(GrhRed.r, GrhRed.g, GrhRed.b, .17f * gap);
            s.Fill.Quad(P(s0, GgY0, .04f), P(s1, GgY0, .04f), P(s1, GgY1, .04f), P(s0, GgY1, .04f), c);
            s.Fill.Quad(P(1f - s1, GgY0, .04f), P(1f - s0, GgY0, .04f), P(1f - s0, GgY1, .04f), P(1f - s1, GgY1, .04f), c);
        }

        if (av > .01f && a >= 0f)
        {
            // light, so the open band still reads red through it (grey means closed)
            Color band = new(GrhCyan.r, GrhCyan.g, GrhCyan.b, .06f * av);
            s.Fill.Quad(P(.5f - a, GgY0, .03f), P(.5f + a, GgY0, .03f), P(.5f + a, GgY1, .03f), P(.5f - a, GgY1, .03f), band);
        }

        s.Fill.End();

        s.Mesh.Begin();
        Color edgeCol = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .85f * panel);
        s.Mesh.Seg(P(0f, GgY0), P(0f, GgY1), edgeCol, w);
        s.Mesh.Seg(P(1f, GgY0), P(1f, GgY1), edgeCol, w);
        s.Mesh.Seg(P(0f, GgY0), P(1f, GgY0), edgeCol, w * .8f);
        float[] tickAt = { 0f, .125f, .5f, 2f / 3f, .75f, .875f, 1f };
        foreach (float t in tickAt) s.Mesh.Seg(P(t, GgY0), P(t, GgY0 - .7f), edgeCol, w * .7f);
        // the line: solid gold
        s.Mesh.Seg(P(.5f, GgY0, -.05f), P(.5f, GgY1, -.05f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, panel), w * 1.6f);
        // the walls (dashed) at the edge and its mirror
        if (wall > .01f)
        {
            Color wc = new(.75f, .93f, .9f, .9f * wall);
            for (float y = GgY0; y < GgY1; y += 1.6f)
            {
                float y2 = Mathf.Min(y + .9f, GgY1);
                s.Mesh.Seg(P(edge, y, -.04f), P(edge, y2, -.04f), wc, w * 1.2f);
                s.Mesh.Seg(P(1f - edge, y, -.04f), P(1f - edge, y2, -.04f), wc, w * 1.2f);
            }
        }

        // the zeros: the first ten, to scale, on the line
        double[] zs = Main.Instance.zetaZeroValues;
        for (int k = 0; k < 10 && k < zs.Length; k++)
        {
            // a zero the ghost was moved from fades as the ghost comes in (the first zero, moved to ¾)
            float al = Mathf.Clamp01(zeros * 10f - k) * zeros * (Mathf.Abs((float)zs[k] - gt) < .5f ? 1f - ghost : 1f);
            if (al > .01f) GgDot(s.Mesh, P(.5f, GgY(zs[k]), -.1f), .55f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, al), w);
        }

        // the ghost pair at height 34.5, hollow and red
        if (ghost > .01f)
        {
            Color gc = new(GrhRed.r, GrhRed.g, GrhRed.b, ghost);
            GgRing(s.Mesh, P(beta, GgY(gt), -.12f), .8f, gc, w);
            GgRing(s.Mesh, P(1f - beta, GgY(gt), -.12f), .8f, gc, w);
        }

        // Alpöge's sweep: a violet wall at its claimed edge
        if (liftv > .01f && lift < .999f)
        {
            Color lc = new(GrhViolet.r, GrhViolet.g, GrhViolet.b, liftv);
            s.Mesh.Seg(P(lift, GgY0, -.08f), P(lift, GgY1, -.08f), lc, w * 2.2f);
            s.Mesh.Seg(P(1f - lift, GgY0, -.08f), P(1f - lift, GgY1, -.08f), lc, w * 2.2f);
        }

        // Masullo's strip: its two edges
        if (av > .01f && a >= 0f)
        {
            Color sc = new(GrhCyan.r, GrhCyan.g, GrhCyan.b, .9f * av);
            s.Mesh.Seg(P(.5f - a, GgY0, -.07f), P(.5f - a, GgY1, -.07f), sc, w * 1.5f);
            s.Mesh.Seg(P(.5f + a, GgY0, -.07f), P(.5f + a, GgY1, -.07f), sc, w * 1.5f);
        }

        // the bars: how far π(x) could stray at x = 10⁸ if the last zero sat at Re s = θ
        float barTop = GgY0 - 9f;
        for (int i = 0; i < GgThetas.Length; i++)
        {
            float th = GgThetas[i], len = GgBarLen(th);
            bool closed = th > .5f + 1e-3f && (closedAll > .5f || GgCleared(th, lift, liftv, a, av));
            Color bc = th < .5f + 1e-3f ? new Color(GrhGold.r, GrhGold.g, GrhGold.b, exp)
                : closed ? new Color(.55f, .56f, .62f, .6f * exp) : new Color(GrhRed.r, GrhRed.g, GrhRed.b, .9f * exp);
            float hw = .9f;
            Vector3 x0 = P(th, barTop), x1 = P(th, barTop - len);
            s.Mesh.Seg(x0 + Vector3.left * hw, x0 + Vector3.right * hw, bc, w);
            s.Mesh.Seg(x0, x1, bc, w * 7f);
            s.Bars[i].TextField.color = th < .5f + 1e-3f ? GrhGold : closed ? GrhAxis : GrhRed;
            s.Bars[i].TextField.alpha = exp;
        }

        s.Mesh.End();

        s.Title.TextField.alpha = panel;
        s.Half.TextField.alpha = panel;
        foreach (TextBox t in s.Ticks) t.TextField.alpha = panel;
        s.Zeros.TextField.alpha = zeros;
        s.Wall.TextField.alpha = wall;
        s.Gap.TextField.alpha = gap;
        s.ExpTitle.TextField.alpha = exp;
        // under the ghost, centred in the band between ½ and the wall (it ran past the wall and the panel's edge in 9:16)
        s.Ghost.TextField.text = $"a zero here, at {GgFrac(beta)}:\nπ(x) − li(x) up to x<sup><size=150%>{GgFrac(beta)}</size></sup>";
        s.Ghost.transform.position = new Vector3(P(.6875f, 0f, -.2f).x, P(beta, GgY(gt), -.2f).y - 3.4f, P(beta, 0f, -.2f).z);
        s.Ghost.TextField.alpha = ghost;
        // right of its wall, above the zeros; the ⅔ stop is named only where a line dwells on it (gg.liftmid)
        string liftText = verified > .5f
            ? (lift > .55f ? "bound" : "proof:  ½")
            : (lift > .7f ? "Alpöge's note" : lift > .55f ? (liftMid > .5f ? "the lifts alone:  ⅔" : "Alpöge's note") : "Alpöge's note:  ½");
        s.Lift.TextField.text = liftText;
        float liftOff = (verified > .5f && lift > .72f) ? -4.8f : .5f;
        s.Lift.transform.position = P(lift, GgY(51.2), -.2f) + new Vector3(liftOff, 0f, 0f);
        s.Lift.TextField.alpha = liftv * (lift < .999f ? 1f : 0f);
        // the strip's label is a legend in the panel's top-left corner (following the edge, it crossed the line)
        s.Strip.TextField.alpha = av * (a >= 0f ? 1f : 0f);
    }

    static string GgFrac(float v) =>
        Mathf.Abs(v - .75f) < .005f ? "¾" : Mathf.Abs(v - .875f) < .005f ? "⅞" : Mathf.Abs(v - 2f / 3f) < .005f ? "⅔" : Mathf.Abs(v - .5f) < .005f ? "½"
        : v.ToString("0.00", CultureInfo.InvariantCulture);

    static void GgDot(LiveMesh m, Vector3 at, float r, Color col, float w)
    {
        for (int i = 0; i < 10; i++)
        {
            float t = i / 10f * Mathf.PI;
            m.Seg(at + new Vector3(Mathf.Cos(t), Mathf.Sin(t), 0f) * r, at - new Vector3(Mathf.Cos(t), Mathf.Sin(t), 0f) * r, col, w * 2.4f);
        }
    }

    static void GgRing(LiveMesh m, Vector3 at, float r, Color col, float w)
    {
        for (int i = 0; i < 24; i++)
        {
            float a0 = i / 24f * Mathf.PI * 2f, a1 = (i + 1) / 24f * Mathf.PI * 2f;
            m.Seg(at + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * r, at + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * r, col, w * 1.3f);
        }
    }

    Vector3 GrhGapPoint(string part)
    {
        Vector3 o = GrhGapOrigin;
        float edge = Mathf.Clamp(Tw("gg.edge", .875f), .5f, 1f), beta = Mathf.Clamp(Tw("gg.beta", .75f), .5f, 1f);
        if (part.StartsWith("bar:") && float.TryParse(part.Substring(4), NumberStyles.Float, CultureInfo.InvariantCulture, out float th))
            return o + new Vector3(GgX(th), GgY0 - 9f - GgBarLen(th), -.2f);
        return part switch
        {
            "line" => o + new Vector3(0f, GgY(30), -.2f),
            "wall" or "edge" => o + new Vector3(GgX(edge), GgY(26), -.2f),
            "ghost" => o + new Vector3(GgX(beta), GgY(Tw("gg.gt", 34.5f)), -.2f),
            "lift" => o + new Vector3(GgX(Mathf.Clamp(Tw("gg.lift", 1f), .5f, 1f)), GgY(40), -.2f),
            "strip" => o + new Vector3(GgX(.5f + Mathf.Max(0f, Tw("gg.a", 0f))), GgY(20), -.2f),
            "top" => o + new Vector3(0f, GgY1 + 9.2f, -.2f),
            _ => o,
        };
    }
}
