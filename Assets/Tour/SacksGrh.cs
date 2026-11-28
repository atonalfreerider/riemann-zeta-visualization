using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The man-versus-machine segments on two claimed proofs of the Generalized Riemann Hypothesis (grh1 … grh8;
/// docs/experiments/grh-script.md). Nine worlds, each at its own origin far from the others, each set up by one action and
/// then driven by eased parameters (exp:tw):
///   exp:grh:wobble   the note's weighted prime sum: the zeros' chain, the chart of its wobble, the two mirrors, the ghost
///                    zero, Schoenfeld's band and E8's eight hours (SacksGrhWobble.cs; parameters gw.*)
///   exp:grh:curve    y² = x³ + 1 over F_p: E8's clock sorting the primes, the hexagonal lattice and the circle of radius √p,
///                    the critical line wound onto it, the counts in their band, Frobenius raised to powers (SacksGrhCurve.cs;
///                    parameters gc.*)
///   exp:grh:stacks   Bombieri–Stepanov: a stack of √q rings on every point of the curve, the single pole at infinity, the
///                    count; the note's chain of theta lifts (SacksGrhStacks.cs; parameters gs.*)
///   exp:grh:spiral   the Sacks spiral with the note's weights on the prime powers up to X and its √X turns (SacksGrhSpiral.cs;
///                    parameters gp.*)
///   exp:grh:orbits   the human proof's primes as loops: each prime a closed orbit of length log p, its comb of poles 2πk/log p,
///                    the combs meeting only at 0 (and nearly at 2¹⁹ ≈ 3¹²), a function field's combs that all repeat, and
///                    the test window that only the primes below T can reach (SacksGrhOrbits.cs; parameters go.*)
///   exp:grh:strip    the human proof's strip: zeros seen only within |Re ρ − ½| < a, the balance of the trace formula, a
///                    ghost zero that would drop out as the strip narrows (SacksGrhStrip.cs; parameters gt.*)
///   exp:grh:card     the two proofs side by side, row by row (SacksGrhCard.cs; parameters gv.*)
///   exp:grh:maximal  y² = x³ + 1 over F_{p²}, p ≡ 2 mod 3: the two Frobenius points squared onto −p, a double zero
///                    (SacksGrhMaximal.cs; parameters gm.*)
///   exp:grh:gap      the critical strip as a map of what is known: the line, the zeros found on it, the tour's wall at ⅞, the
///                    open gap between, what a zero there would cost the primes (x^β), and each claim's sweep across it
///                    (SacksGrhGap.cs; parameters gg.*)
///   exp:grh:zetaline ζ's own critical line beside the curve world's lattice: its first zeros as ticks, never periodic, for the
///                    contrast with the zeros of a curve over F_p that repeat once a turn (below; parameter gz.line)
/// Every other exp:grh:VERB goes to the worlds in turn until one takes it. Callouts: exp:callgrh:WORLD/PART:… (GrhPoint).
/// </summary>
public partial class SacksSpiral
{
    // in the empty band between the E-construction panels (to ~55000) and E8's Lie world (62000): below 65536 positions resolve
    // to 1/256 of a unit (past 131072 only to 1/64, too coarse for the small rings)
    const float GrhWobbleOffset = 56500f, GrhCurveOffset = 58000f, GrhStackOffset = 59500f, GrhSpiralOffset = 60500f;

    public Vector3 GrhWobbleOrigin => Center + new Vector3(GrhWobbleOffset, 0f, 0f);
    public Vector3 GrhCurveOrigin => Center + new Vector3(GrhCurveOffset, 0f, 0f);
    public Vector3 GrhStackOrigin => Center + new Vector3(GrhStackOffset, 0f, 0f);
    public Vector3 GrhSpiralOrigin => Center + new Vector3(GrhSpiralOffset, 0f, 0f);
    // the human proof's worlds (and the card that sets the two proofs side by side), a row above, at y = 800
    public Vector3 GrhOrbitsOrigin => Center + new Vector3(57250f, 800f, 0f);
    public Vector3 GrhStripOrigin => Center + new Vector3(58750f, 800f, 0f);
    public Vector3 GrhCardOrigin => Center + new Vector3(60250f, 800f, 0f);
    public Vector3 GrhProofOrigin => Center + new Vector3(55500f, 800f, 0f);

    /// <summary>exp:grh:VERB[:ARGS…] (the arguments already resolved for the frame's shape).</summary>
    public void GrhCommand(string verb, string[] args)
    {
        switch (verb)
        {
            case "wobble": GrhWobbleInit(); return;
            case "curve": GrhCurveInit(); return;
            case "stacks": GrhStacksInit(); return;
            case "spiral": GrhSpiralInit(); return;
            case "zetaline": GrhZetaLineInit(); return;
            case "orbits": GrhOrbitsInit(); return;
            case "strip": GrhStripInit(); return;
            case "card": GrhCardInit(); return;
            case "maximal": GrhMaximalInit(); return;
            case "gap": GrhGapInit(); return;
            case "proof": GrhProofInit(); return;
        }

        if (GrhWobbleCommand(verb, args) || GrhCurveCommand(verb, args) || GrhStacksCommand(verb, args) || GrhSpiralCommand(verb, args)
            || GrhOrbitsCommand(verb, args) || GrhStripCommand(verb, args) || GrhCardCommand(verb, args)) return;
        Debug.LogWarning($"exp:grh: no world takes the verb '{verb}'");
    }

    /// <summary>A point for a callout, WORLD/PART (e.g. wobble/tip, curve/lattice/alpha, stacks/inf, spiral/n=97: '=' stands for the
    /// part's own ':').</summary>
    public Vector3 GrhPoint(string what)
    {
        int k = what.IndexOf('/');
        string world = (k < 0 ? what : what.Substring(0, k)).ToLowerInvariant(), part = k < 0 ? "" : what.Substring(k + 1);
        // actions are split at ':', so a script writes a part's own colons as '=' (exp:callgrh:wobble/hours=mean:…)
        part = part.Replace('=', ':');
        return world switch
        {
            "wobble" => GrhWobblePoint(part),
            "curve" => GrhCurvePoint(part),
            "stacks" => GrhStacksPoint(part),
            "spiral" => GrhSpiralPoint(part),
            "zetaline" => GrhZetaLinePoint(part),
            "orbits" => GrhOrbitsPoint(part),
            "strip" => GrhStripPoint(part),
            "card" => GrhCardPoint(part),
            "maximal" => GrhMaximalPoint(part),
            "gap" => GrhGapPoint(part),
            "proof" => GrhProofPoint(part),
            _ => Center,
        };
    }

    // ---- ζ's critical line beside the curve world's lattice (exp:grh:zetaline; gz.line 0 … 1, gz.zeros 0 … 12) ----------------

    class GzScene
    {
        public Transform Root;
        public LiveMesh Mesh;
        public TextBox Title, Note;
        public readonly List<TextBox> Ticks = new();
        public string Sig = "";
    }

    GzScene gz;
    const float GzX = 120f, GzScale = 1.25f, GzY0 = -40f;

    /// <summary>The line's foot (t = 0) in the world: right of the curve world's lattice (which is centred at x = 80).</summary>
    Vector3 GzBase => GrhCurveOrigin + new Vector3(GzX, GzY0, 0f);

    void GrhZetaLineInit()
    {
        ClearTweens("gz.");
        Transform old = ExpRoot().Find("GRH zeta line");
        if (old != null) Destroy(old.gameObject);
        gz = new GzScene { Root = ExpGroup("GRH zeta line").transform };
        gz.Mesh = new LiveMesh(gz.Root, "line", Factory.SoftGlowIntensity, -8);
        double[] zs = Main.Instance.zetaZeroValues;
        for (int k = 0; k < 12 && k < zs.Length; k++)
        {
            TextBox l = ExpLabelWide(gz.Root, zs[k].ToString("0.00", CultureInfo.InvariantCulture), GzBase, 16f, GrhGold, TextAlignmentOptions.Left);
            l.gameObject.SetActive(false);
            gz.Ticks.Add(l);
        }

        gz.Title = ExpLabelWide(gz.Root, "ζ:  Re s = ½", GzBase + new Vector3(0f, -3.2f, -.2f), 22f, Color.white);
        gz.Note = ExpLabelWide(gz.Root, "zeros at 14.13, 21.02, 25.01, …\nno period:  the line never closes", GzBase + new Vector3(0f, -8f, -.2f), 17f, GrhGold);
        StartCoroutine(GrhZetaLineLoop(gz));
    }

    IEnumerator GrhZetaLineLoop(GzScene s)
    {
        while (s == gz && s.Root != null)
        {
            float vis = Tw("gz.line", 0f), zeros = Tw("gz.zeros", 12f);
            Camera cam = Camera.main;
            float dist = cam != null ? Vector3.Distance(cam.transform.position, GzBase) : 100f;
            float w = Mathf.Clamp(dist * .0019f, .04f, 1.2f);
            string sig = $"{vis:F3}|{zeros:F2}|{w:F3}";
            if (sig != s.Sig)
            {
                s.Sig = sig;
                double[] zs = Main.Instance.zetaZeroValues;
                s.Mesh.Begin();
                Vector3 b = GzBase;
                float top = 0f;
                for (int k = 0; k < s.Ticks.Count; k++) top = Mathf.Max(top, (float)zs[k] * GzScale);
                top += 4f;
                s.Mesh.Seg(b, b + Vector3.up * top, new Color(1f, 1f, 1f, .85f * vis), w * 1.4f);
                for (int k = 0; k < s.Ticks.Count; k++)
                {
                    float a = Mathf.Clamp01(zeros - k) * vis;
                    Vector3 at = b + Vector3.up * ((float)zs[k] * GzScale);
                    s.Mesh.Seg(at + Vector3.left * 1.3f, at + Vector3.right * 1.3f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, a), w * 2.2f);
                    TextBox l = s.Ticks[k];
                    bool on = a > .01f && k % 2 == 0; // every other height, so the labels never touch
                    if (l.gameObject.activeSelf != on) l.gameObject.SetActive(on);
                    if (on)
                    {
                        l.transform.position = at + new Vector3(2f, 0f, -.2f);
                        l.TextField.alpha = a;
                    }
                }

                s.Mesh.End();
                s.Title.TextField.alpha = vis;
                s.Note.TextField.alpha = vis;
            }

            yield return null;
        }
    }

    Vector3 GrhZetaLinePoint(string part)
    {
        double[] zs = Main.Instance.zetaZeroValues;
        if (part.StartsWith("zero:") && int.TryParse(part.Substring(5), out int k) && k >= 1 && k <= zs.Length)
            return GzBase + Vector3.up * ((float)zs[k - 1] * GzScale) + Vector3.back * .2f;
        return part == "top" ? GzBase + Vector3.up * ((float)zs[Mathf.Min(11, zs.Length - 1)] * GzScale + 4f) : GzBase;
    }
}
