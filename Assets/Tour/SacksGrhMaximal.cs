using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// A maximal curve: y² = x³ + 1 over F_{p²} for p ≡ 2 (mod 3), beside the curve world's powers (exp:grh:maximal; the grh8
/// segment). Over F_p its Frobenius eigenvalues are ±i√p (a_p = 0); over F_{p²} they are squared, and both land on −p:
/// one double zero, and #E(F_{p²}) = p² + 1 + 2p = (p + 1)², the most points Hasse's bound allows. (Masullo's §14.2 cites
/// maximal curves for why his method does not carry over to function fields.) Normalised by √p, the two points sit at ±i
/// on the unit circle; squaring doubles each angle, from +90° and −90° to 180° both. Parameters (exp:tw):
///   gm.max   0 … 1: the circle, the two points and their labels
///   gm.sq    0 … 1: the squaring: each point turns along the circle to twice its angle; at 1 they meet, and flare
///   gm.p     the prime (default 11; any p ≡ 2 mod 3, p ≥ 5)
/// Callouts: maximal/alpha, maximal/conj, maximal/meet.
/// </summary>
public partial class SacksSpiral
{
    class GmScene
    {
        public Transform Root;
        public LiveMesh Mesh;
        public TextBox Title, Alpha, Conj, Meet, Count;
        public string Sig = "";
    }

    GmScene gm;
    const float GmRadius = 13f;

    /// <summary>The panel's centre: right of the curve world's powers (which are centred at x = 240 and reach about 282).</summary>
    Vector3 GmCentre => GrhCurveOrigin + new Vector3(330f, 0f, 0f);

    void GrhMaximalInit()
    {
        ClearTweens("gm.");
        Transform old = ExpRoot().Find("GRH maximal");
        if (old != null) Destroy(old.gameObject);
        gm = new GmScene { Root = ExpGroup("GRH maximal").transform };
        gm.Mesh = new LiveMesh(gm.Root, "maximal", Factory.GlowIntensity, -6);
        Vector3 c = GmCentre;
        gm.Title = ExpLabelWide(gm.Root, "", c + new Vector3(0f, GmRadius + 6.5f, -.2f), 22f, Color.white);
        gm.Alpha = ExpLabelWide(gm.Root, "", c, 20f, GrhCyan, TextAlignmentOptions.Left);
        gm.Conj = ExpLabelWide(gm.Root, "", c, 20f, GrhCyan, TextAlignmentOptions.Left);
        // inside the circle, above the axis and the point where the two meet (outside it would leave a 9:16 frame on the
        // left); small enough that both lines stay inside the circle
        // three short lines, right-aligned just left of the vertical axis, so no axis runs through them
        gm.Meet = ExpLabelWide(gm.Root, "", c + new Vector3(-.9f, 6.2f, -.2f), 14f, GrhRed, TextAlignmentOptions.Right);
        // two lines, so the count fits a 9:16 frame's width
        gm.Count = ExpLabelWide(gm.Root, "", c + new Vector3(0f, -GmRadius - 6.8f, -.2f), 18f, Color.white);
        StartCoroutine(GrhMaximalLoop(gm));
    }

    IEnumerator GrhMaximalLoop(GmScene s)
    {
        while (s == gm && s.Root != null)
        {
            float vis = Mathf.Clamp01(Tw("gm.max", 0f)), sq = Mathf.Clamp01(Tw("gm.sq", 0f));
            int p = Mathf.RoundToInt(Tw("gm.p", 11f));
            if (p < 5 || p % 3 != 2) p = 11;
            Camera cam = Camera.main;
            float dist = cam != null ? Vector3.Distance(cam.transform.position, GmCentre) : 100f;
            float w = Mathf.Clamp(dist * .0019f, .04f, 1.2f);
            string sig = $"{vis:F3}|{sq:F4}|{p}|{w:F3}";
            if (sig != s.Sig)
            {
                s.Sig = sig;
                GmDraw(s, vis, sq, p, w);
            }

            yield return null;
        }
    }

    void GmDraw(GmScene s, float vis, float sq, int p, float w)
    {
        Vector3 c = GmCentre;
        float e = Mathf.SmoothStep(0f, 1f, sq);
        // the two points: +90° and −90°, each turned to twice its angle (180° and −180°: the same point)
        float aA = Mathf.PI * .5f * (1f + e), aC = -Mathf.PI * .5f * (1f + e);
        Vector3 pa = c + new Vector3(Mathf.Cos(aA), Mathf.Sin(aA), 0f) * GmRadius, pc = c + new Vector3(Mathf.Cos(aC), Mathf.Sin(aC), 0f) * GmRadius;
        s.Mesh.Begin();
        Color ring = new(GrhCyan.r, GrhCyan.g, GrhCyan.b, .55f * vis), axis = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .5f * vis);
        for (int i = 0; i < 96; i++)
        {
            float a0 = i / 96f * Mathf.PI * 2f, a1 = (i + 1) / 96f * Mathf.PI * 2f;
            s.Mesh.Seg(c + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * GmRadius, c + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * GmRadius, ring, w);
        }

        s.Mesh.Seg(c + Vector3.left * (GmRadius + 2f), c + Vector3.right * (GmRadius + 2f), axis, w * .7f);
        s.Mesh.Seg(c + Vector3.down * (GmRadius + 2f), c + Vector3.up * (GmRadius + 2f), axis, w * .7f);
        // the arcs each point has swept
        Color trail = new(1f, 1f, 1f, .28f * vis * (1f - Mathf.Clamp01((sq - .92f) / .08f)));
        int n = Mathf.Max(1, Mathf.RoundToInt(24 * e));
        for (int i = 0; i < n && e > .001f; i++)
        {
            float t0 = i / (float)n * e, t1 = (i + 1) / (float)n * e;
            float b0 = Mathf.PI * .5f * (1f + t0), b1 = Mathf.PI * .5f * (1f + t1);
            s.Mesh.Seg(c + new Vector3(Mathf.Cos(b0), Mathf.Sin(b0), 0f) * (GmRadius + .9f), c + new Vector3(Mathf.Cos(b1), Mathf.Sin(b1), 0f) * (GmRadius + .9f), trail, w * .8f);
            s.Mesh.Seg(c + new Vector3(Mathf.Cos(-b0), Mathf.Sin(-b0), 0f) * (GmRadius + .9f), c + new Vector3(Mathf.Cos(-b1), Mathf.Sin(-b1), 0f) * (GmRadius + .9f), trail, w * .8f);
        }

        // the points (a disc as a fan of segments), and the flare when they meet
        Color dot = new(GrhCyan.r, GrhCyan.g, GrhCyan.b, vis);
        GmDot(s.Mesh, pa, .75f, dot, w);
        GmDot(s.Mesh, pc, .75f, dot, w);
        float meet = Mathf.Clamp01((sq - .92f) / .08f) * vis;
        if (meet > .01f)
        {
            Vector3 m = c + Vector3.left * GmRadius;
            for (int k = 0; k < 2; k++)
            {
                float r = 1.6f + 1.4f * k;
                Color fl = new(GrhRed.r, GrhRed.g, GrhRed.b, meet * (1f - .35f * k));
                for (int i = 0; i < 40; i++)
                {
                    float a0 = i / 40f * Mathf.PI * 2f, a1 = (i + 1) / 40f * Mathf.PI * 2f;
                    s.Mesh.Seg(m + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), -.1f) * r, m + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), -.1f) * r, fl, w * 1.2f);
                }
            }
        }

        s.Mesh.End();
        string ps = p.ToString(CultureInfo.InvariantCulture), q = (p * p).ToString(CultureInfo.InvariantCulture);
        long count = (long)p * p + 1 + 2L * p;
        s.Title.TextField.text = $"y² = x³ + 1,  p = {ps}  (hour {p % 30})";
        s.Title.TextField.alpha = vis;
        s.Alpha.TextField.text = e < .5f ? $"α/√{ps} = i" : $"α²/{ps} = −1";
        s.Alpha.transform.position = pa + new Vector3(1.4f, 1.4f, -.2f);
        s.Alpha.TextField.alpha = vis * (1f - meet);
        s.Conj.TextField.text = e < .5f ? $"ᾱ/√{ps} = −i" : $"ᾱ²/{ps} = −1";
        s.Conj.transform.position = pc + new Vector3(1.4f, -1.4f, -.2f);
        s.Conj.TextField.alpha = vis * (1f - meet);
        // on a dark band: the circle's axes run through it
        s.Meet.TextField.text = $"over F<sub>{q}</sub>:\nα² = ᾱ² = −{ps}\na double zero";
        s.Meet.TextField.alpha = meet;
        s.Count.TextField.text = $"#E(F<sub>{q}</sub>) = {q} + 1 + {2 * p} = {GrhNum(count)} = {p + 1}²\nthe most Hasse allows:  maximal";
        s.Count.TextField.alpha = meet;
    }

    static void GmDot(LiveMesh m, Vector3 at, float r, Color col, float w)
    {
        for (int i = 0; i < 12; i++)
        {
            float a = i / 12f * Mathf.PI;
            m.Seg(at + new Vector3(Mathf.Cos(a), Mathf.Sin(a), -.05f) * r, at - new Vector3(Mathf.Cos(a), Mathf.Sin(a), .05f) * r, col, w * 2.4f);
        }
    }

    Vector3 GrhMaximalPoint(string part)
    {
        float sq = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Tw("gm.sq", 0f)));
        Vector3 c = GmCentre;
        switch (part)
        {
            case "alpha":
            {
                float a = Mathf.PI * .5f * (1f + sq);
                return c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), -.2f) * GmRadius;
            }
            case "conj":
            {
                float a = -Mathf.PI * .5f * (1f + sq);
                return c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), -.2f) * GmRadius;
            }
            case "meet": return c + new Vector3(-GmRadius, 0f, -.2f);
            default: return c;
        }
    }
}
