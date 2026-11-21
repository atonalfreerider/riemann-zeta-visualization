using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The stacks world of the segments on the claimed proof (grh3, grh4; docs/experiments/grh-script.md), set up by
/// exp:grh:stacks: Bombieri–Stepanov's count with multiplicity on the curve y² = x³ + 1 over F_q, and the note's chain of
/// theta lifts. Four pictures lie in the plane of the page side by side along x from O = GrhStackOrigin; heights come out
/// of the page toward the camera (Vector3.back).
///   P1, round O + (0, 2)    the necklace: the curve's n finite points (counted here: 47 over F_49, 191 over F_169) on a
///                           circle of radius 18, each growing a stack of √q gold rings (the auxiliary function is an
///                           r-th power, r = √q, so it vanishes r times over at every point); the point at infinity P∞ at
///                           the centre with its pole (a cyan column, schematic, not to scale); under them the count as
///                           two bars (the zeros n·√q against the pole's order rA + qB) and the bound it gives
///   P2, round O + (70, 0)   a function near one of its zeros, x^m·(1 − x²/2): m = 1 crosses, 2 touches, 7 lies flat
///   P3, round O + (140, 0)  the note's chain of theta lifts U(X₀) → U(X₁) → … → U(X_m) rising from the prime sum, and beside
///                           its base the multiplicity the lifts win, one ring per lift (the note's claim, not established)
///   P4, round O + (215, 0)  the dictionary between the finite field and the whole numbers, row by row
/// Parameters (exp:tw; every one is read every frame):
///   gs.q       49 (default) or 169 (values below 100 mean 49): the field; the necklace and its numbers are rebuilt when it
///              changes
///   gs.points  0 … 1: the n finite points appear one by one, clockwise from the top (P∞ and its label fade in at the start)
///   gs.rings   0 … √q: every point's stack grows ring by ring (the last ring fades in with the fraction); the label
///              "√q = r rings" fades in as the first ring completes
///   gs.pole    0 … 1: the pole at infinity: a column out of the page wound with 24 rings grows; its order fades in at the top
///   gs.bars    0 … 1: the two bars and their labels
///   gs.fill    0 … 1: the gold bar fills toward n·√q/pole of the cyan one; its label counts the stacks in, k × √q = k√q
///   gs.result  0 … 1: the inequality, the bound it gives against the true count, and Bombieri's general bound
///   gs.demo    0 … 1: P2;  gs.m 1 … 7 (default 1): the zero's multiplicity (between whole m the two curves are blended)
///   gs.chain   0 … 1: P3;  gs.links 0 … 12: the links drawn (the newest fades in; "U(X_m)" names the last from 6 on)
///   gs.twist   degrees (default 0): the chain turned about its own vertical axis; at 0 the even links lie in the page
///              and the odd ones meet a camera at azimuth −90 edge on (≈ 35 shows both in an oblique shot)
///   gs.won     0 … 1: the stack of multiplicity won beside the chain's base, one ring per lift (per link after the first)
///   gs.claim   0 … 1: the note's claim above the chain
///   gs.dict    0 … 5: P4: the header (from .5) and rows 1 … 4 (row r from r + .5), each fading in over half a unit
/// Verb: exp:grh:stacksflare:PART[:RADIUS[:SECONDS]], a white flare at a callout part. Callouts: exp:callgrh:stacks/PART
/// (GrhStacksPoint; an action cannot carry ':' inside its target, so write point/3 for point:3). Groups, one per piece that
/// exp:mute, exp:focus and exp:pulse may take by name: "GRH Stacks necklace", "GRH Stacks inf", "GRH Stacks rings",
/// "GRH Stacks pole", "GRH Stacks bar zeros", "GRH Stacks bar pole", "GRH Stacks result", "GRH Stacks demo",
/// "GRH Stacks chain", "GRH Stacks won", "GRH Stacks claim", "GRH Stacks dict" (and the empty "GRH Stacks" that keeps the
/// frame loop alive).
/// </summary>
public partial class SacksSpiral
{
    // ---- layout, in world units from O; the page is the XY plane ---------------------------------------------------------
    // P1: the necklace's centre O + (0, GsNeckY) and radius, P∞'s marker, the pole's column and its rings, the two bars
    const float GsNeckY = 2f, GsNeckR = 18f, GsInfR = 1.3f, GsPoleH = 14f, GsPoleRingR = 1f;
    const int GsPoleRings = 24;
    const float GsBarX = -22f, GsBarLen = 44f, GsBarZerosY = -25f, GsBarPoleY = -30f, GsBarHalf = 1f;
    // P2: x^m·(1 − x²/2) for |x| ≤ 1.2, 15 units per unit across, each m scaled to ±9 units
    const float GsDemoX = 70f, GsDemoRange = 1.2f, GsDemoScale = 15f, GsDemoHalfY = 9f;
    const int GsDemoSamples = 241;
    // P3: the base B = O + (GsChainX, GsBaseY); link j centred GsLinkFirst + j·GsLinkPitch above it, 3.2 across and 1.9 up
    // (pitch 2.9 < 2 × 1.9, so each link passes through the next; 2 × 2.9 > 2 × 1.9, so links j and j + 2 never touch)
    const float GsChainX = 140f, GsBaseY = -16f, GsLinkRx = 3.2f, GsLinkRy = 1.9f, GsLinkPitch = 2.9f, GsLinkFirst = 1.6f;
    const float GsWonDx = -7f, GsWonR = .75f, GsWonHs = .55f;
    const int GsMaxLinks = 12;
    // P4: two columns GsDictColW wide either side of x = GsDictX, the table no taller than GsDictMaxH
    const float GsDictX = 215f, GsDictColW = 25f, GsDictMaxH = 34f, GsDictPad = .9f;
    const long GsSeed = 1469598103934665603L;

    static readonly Color GsWhite = new(.93f, .94f, 1f), GsNote = new(.8f, .83f, .93f), GsLinkCol = new(1f, .92f, .72f);
    static readonly Vector3[] GsCircle16 = GsUnitCircle(16), GsCircle24 = GsUnitCircle(24), GsCircle32 = GsUnitCircle(32);
    static readonly Vector3[] GsOctaDirs = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
    static readonly int[] GsOctaFaces = { 0, 2, 4, 2, 1, 4, 1, 3, 4, 3, 0, 4, 2, 0, 5, 1, 2, 5, 3, 1, 5, 0, 3, 5 };
    // the pictures' middles, for the zoom that sets the line widths
    static readonly Vector3[] GsFocus = { new(0f, -6f, 0f), new(GsDemoX, 0f, 0f), new(GsChainX - 6f, 2f, 0f), new(GsDictX, 0f, 0f) };

    /// <summary>A pooled label: its alpha and active state are written only when they change, so a mute or focus holds.</summary>
    class GsLabel
    {
        public TextBox Box;
        public float Alpha = -1f;
        public bool On = true;
    }

    class GsScene
    {
        public Transform Root, NecklaceG, InfG, RingsG, PoleG, BarZG, BarPG, ResultG, DemoG, ChainG, WonG, ClaimG, DictG;
        public LiveMesh Dots, Inf, RingsFull, RingsTop, Pole, BarZ, BarP, DemoAxis, DemoCurve, Chain, Won, Rules;
        public GsLabel InfTag, RingsTag, PoleTag, BarZTag, BarPTag, Result, Caption, BaseTag, LastLink, WonTag, Claim;
        public readonly GsLabel[] MTags = new GsLabel[3], LinkTags = new GsLabel[4];
        public readonly GsLabel[,] Cells = new GsLabel[5, 2];

        // the field: q, √q = R, the N finite points, the pole's order at P∞ and the bound on the count it gives
        public int Q, R, N, A, B, PoleOrder, Bound, Zeros = -1;
        public float Hs, Rr, Dot;
        public Vector3[] Pts = new Vector3[0];

        // P2's curves for m = 1 … 8, each scaled to ±GsDemoHalfY; P4's rows (world y of their tops and bottoms)
        public readonly float[][] DemoY = new float[9][];
        public readonly float[] RowTop = new float[5], RowBottom = new float[5], RowAlpha = new float[5];

        public float W;
        public long SigDots = long.MinValue, SigInf = long.MinValue, SigFull = long.MinValue, SigTop = long.MinValue;
        public long SigPole = long.MinValue, SigBarZ = long.MinValue, SigDemo = long.MinValue, SigChain = long.MinValue;
        public long SigWon = long.MinValue, SigDict = long.MinValue;
        public float FadeBarZ = -1f, FadeBarP = -1f, FadeAxis = -1f, FadeCurve = -1f, FadeChain = -1f, FadeWon = -1f;
    }

    GsScene gsWorld;

    // ---- set-up --------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:stacks: build the four pictures (all hidden until their parameters rise) and start the frame loop.</summary>
    void GrhStacksInit()
    {
        ClearTweens("gs.");
        // a second set-up replaces the first: its groups go, and its loop stops on seeing a new scene
        List<GameObject> old = new();
        foreach (Transform g in ExpRoot())
            if (g.name.StartsWith("GRH Stacks", StringComparison.Ordinal)) old.Add(g.gameObject);
        foreach (GameObject g in old) Destroy(g);

        Vector3 o = GrhStackOrigin;
        GsScene s = new();
        gsWorld = s;
        s.Root = ExpGroup("GRH Stacks").transform;
        GsBuildNecklace(s, o);
        GsBuildDemo(s, o);
        GsBuildChain(s, o);
        GsBuildDict(s, o);
        StartCoroutine(GsWorldLoop(s));
    }

    void GsBuildNecklace(GsScene s, Vector3 o)
    {
        Vector3 c = o + new Vector3(0f, GsNeckY, 0f);
        s.NecklaceG = ExpGroup("GRH Stacks necklace").transform;
        s.Dots = new LiveMesh(s.NecklaceG, "points", Factory.SoftGlowIntensity, -8);

        s.InfG = ExpGroup("GRH Stacks inf").transform;
        s.Inf = new LiveMesh(s.InfG, "point at infinity", Factory.GlowIntensity, -7);
        s.InfTag = GsTag(s.InfG, "P<sub>∞</sub>", c + new Vector3(0f, -GsInfR - .7f - GsHalf(16f), -.1f), 16f, GrhCyan);

        // the stacks: the complete rings in one mesh (rebuilt when a ring completes), the ring growing in another
        s.RingsG = ExpGroup("GRH Stacks rings").transform;
        s.RingsFull = new LiveMesh(s.RingsG, "stacks", Factory.SoftGlowIntensity, -9);
        s.RingsTop = new LiveMesh(s.RingsG, "stacks growing", Factory.SoftGlowIntensity, -9);
        s.RingsTag = GsTag(s.RingsG, "", c, 14f, GrhGold); // its text and place go with the field (GsField)

        // the pole: a column out of the page from P∞; its order above the column's top (inside the necklace in every view)
        s.PoleG = ExpGroup("GRH Stacks pole").transform;
        s.Pole = new LiveMesh(s.PoleG, "pole", Factory.GlowIntensity, -6);
        s.PoleTag = GsTag(s.PoleG, "", c + new Vector3(0f, 1.4f + 1.2f * GsHalf(15f), -GsPoleH), 15f, GrhCyan);

        // the bars, their labels just above them (left-aligned on the bars' left end)
        s.BarZG = ExpGroup("GRH Stacks bar zeros").transform;
        s.BarZ = new LiveMesh(s.BarZG, "zeros", Factory.SoftGlowIntensity, -6);
        s.BarZTag = GsTag(s.BarZG, "", o + new Vector3(GsBarX, GsBarZerosY + GsBarHalf + .35f + GsHalf(15f), -.1f), 15f, GrhGold,
            TextAlignmentOptions.Left);
        s.BarPG = ExpGroup("GRH Stacks bar pole").transform;
        s.BarP = new LiveMesh(s.BarPG, "pole", Factory.SoftGlowIntensity, -6);
        s.BarPTag = GsTag(s.BarPG, "", o + new Vector3(GsBarX, GsBarPoleY + GsBarHalf + .35f + GsHalf(15f), -.1f), 15f, GrhCyan,
            TextAlignmentOptions.Left);
        // the pole's bar is the yardstick: always the full GsBarLen
        s.BarP.Begin();
        s.BarP.Quad(o + new Vector3(GsBarX, GsBarPoleY - GsBarHalf, 0f), o + new Vector3(GsBarX + GsBarLen, GsBarPoleY - GsBarHalf, 0f),
            o + new Vector3(GsBarX + GsBarLen, GsBarPoleY + GsBarHalf, 0f), o + new Vector3(GsBarX, GsBarPoleY + GsBarHalf, 0f),
            new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, .88f));
        s.BarP.End();

        // the result: two lines centred under the bars
        s.ResultG = ExpGroup("GRH Stacks result").transform;
        s.Result = GsTag(s.ResultG, "", o + new Vector3(0f, GsBarPoleY - GsBarHalf - .5f - 2f * GsHalf(14f), -.1f), 14f, GsWhite);
    }

    void GsBuildDemo(GsScene s, Vector3 o)
    {
        Vector3 d = o + new Vector3(GsDemoX, 0f, 0f);
        s.DemoG = ExpGroup("GRH Stacks demo").transform;
        s.DemoAxis = new LiveMesh(s.DemoG, "axis", Factory.NoGlow, -6);
        s.DemoCurve = new LiveMesh(s.DemoG, "curve", Factory.GlowIntensity, -5);
        s.Caption = GsTag(s.DemoG, "a function near one of its zeros", d + new Vector3(0f, GsDemoHalfY + .9f + GsHalf(15f), -.1f), 15f, GsNote);
        GsFit(s.Caption, 15f, 40f);
        string[] tags = { "m = 1: it crosses", "m = 2: it touches", "m = 7: it lies flat — a root 7 times over" };
        float step = 2f * GsHalf(14f) + .3f, y = -(GsDemoHalfY + .9f + GsHalf(14f));
        for (int k = 0; k < 3; k++)
        {
            s.MTags[k] = GsTag(s.DemoG, tags[k], d + new Vector3(-17.5f, y - k * step, -.1f), 14f, GsWhite, TextAlignmentOptions.Left);
            GsFit(s.MTags[k], 14f, 37f);
        }

        // every m's curve, each scaled so that its largest value on |x| ≤ 1.2 is GsDemoHalfY
        for (int m = 1; m <= 8; m++)
        {
            float[] ys = new float[GsDemoSamples];
            double most = 0;
            for (int i = 0; i < GsDemoSamples; i++)
            {
                double x = -GsDemoRange + 2.0 * GsDemoRange * i / (GsDemoSamples - 1);
                double v = Math.Pow(x, m) * (1.0 - x * x / 2.0);
                ys[i] = (float)v;
                most = Math.Max(most, Math.Abs(v));
            }

            float k = (float)(GsDemoHalfY / most);
            for (int i = 0; i < GsDemoSamples; i++) ys[i] *= k;
            s.DemoY[m] = ys;
        }
    }

    void GsBuildChain(GsScene s, Vector3 o)
    {
        Vector3 b = o + new Vector3(GsChainX, GsBaseY, 0f), w = b + new Vector3(GsWonDx, 0f, 0f);
        float lx = GsChainX + GsLinkRx + 1.2f;
        s.ChainG = ExpGroup("GRH Stacks chain").transform;
        s.Chain = new LiveMesh(s.ChainG, "links", Factory.GlowIntensity, -6);
        for (int j = 0; j < 4; j++)
            s.LinkTags[j] = GsTag(s.ChainG, $"U(X<sub>{j}</sub>)", new Vector3(o.x + lx, GsLinkCentre(b, j).y, b.z - .1f), 14f, GsWhite,
                TextAlignmentOptions.Left);
        s.LastLink = GsTag(s.ChainG, "U(X<sub>m</sub>)", new Vector3(o.x + lx, GsLinkCentre(b, 5f).y, b.z - .1f), 14f, GsWhite,
            TextAlignmentOptions.Left);
        // under the base, clear of the first link's bottom (B.y − .3) and of the won stack beside it
        s.BaseTag = GsTag(s.ChainG, "the prime sum up to X", b + new Vector3(0f, -1.6f - GsHalf(14f), -.1f), 14f, GrhGold);
        GsFit(s.BaseTag, 14f, 22f);

        s.WonG = ExpGroup("GRH Stacks won").transform;
        s.Won = new LiveMesh(s.WonG, "multiplicity", Factory.SoftGlowIntensity, -6);
        s.WonTag = GsTag(s.WonG, "multiplicity won: m", w + new Vector3(-GsWonR - .7f, .7f, -.1f), 14f, GrhGold, TextAlignmentOptions.Right);
        GsFit(s.WonTag, 14f, 18f);

        // the claim above the top of the twelfth link (2 units clear: in an oblique view the odd links reach up the screen),
        // centred on the picture (the won label on the left, the names on the right)
        s.ClaimG = ExpGroup("GRH Stacks claim").transform;
        float top = GsLinkCentre(b, GsMaxLinks - 1).y + GsLinkRy;
        s.Claim = GsTag(s.ClaimG, "m ≈ √X lifts, each one more order of vanishing\n(" + Tint(GrhViolet, "the note's claim") + ")",
            new Vector3(o.x + GsChainX - 7f, top + 2f + 2f * GsHalf(14f), b.z - .1f), 14f, GsWhite);
        GsFit(s.Claim, 14f, 40f);
    }

    void GsBuildDict(GsScene s, Vector3 o)
    {
        Vector3 f = o + new Vector3(GsDictX, 0f, 0f);
        s.DictG = ExpGroup("GRH Stacks dict").transform;
        s.Rules = new LiveMesh(s.DictG, "rules", Factory.NoGlow, -6);
        string sx = Tint(GrhViolet, "√X"), band = GrhData.Band.ToString("0.000", CultureInfo.InvariantCulture);
        // the font has no ↦: the map is written with →. Each cell broken by hand into two lines that fit the column (the
        // wrapping stays on as a safety net), so no word is left alone on a line
        string[] text =
        {
            "over a finite field F<sub>q</sub>", "over the whole numbers\n— the note's claim",
            "points: a sum\nof length q", "primes: a sum\nof length X",
            "x → x<sup>q</sup>\nfixes every point", "no Frobenius,\nno derivative",
            "a √q-th power:\n√q rings per point", sx + " theta lifts,\none order each",
            "≤ q + 3√q points\n(Bombieri's count, g = 1)", "wobble ≤ " + band + "·" + sx + "\n(if it holds)",
        };
        float textW = GsDictColW - 2f * GsDictPad;
        for (int i = 0; i < 10; i++)
        {
            int r = i / 2, c = i % 2;
            Color col = r == 0 ? c == 0 ? GrhGold : GrhViolet : GsWhite;
            TextBox t = ExpLabel(s.DictG, r == 0 ? "<b>" + text[i] + "</b>" : text[i], f, 20f, col, TextAlignmentOptions.Left);
            t.TextField.rectTransform.sizeDelta = new Vector2(textW, 4f);
            Outline(t.TextField);
            s.Cells[r, c] = new GsLabel { Box = t };
        }

        // size 20 (× LabelBoost) unless the wrapped table would be taller than GsDictMaxH; then a little smaller each try
        float size = 20f;
        float[] h = new float[5];
        for (int attempt = 0; attempt < 10; attempt++)
        {
            float total = 0f;
            for (int r = 0; r < 5; r++)
            {
                float hr = 0f;
                for (int c = 0; c < 2; c++)
                {
                    TMP_Text tf = s.Cells[r, c].Box.TextField;
                    tf.fontSize = size * LabelBoost;
                    hr = Mathf.Max(hr, tf.GetPreferredValues(textW, 100f).y);
                }

                h[r] = hr + 2f * GsDictPad;
                total += h[r];
            }

            if (total <= GsDictMaxH || size <= 10f) break;
            size *= .93f;
        }

        float sum = 0f;
        foreach (float v in h) sum += v;
        float y = f.y + sum * .5f;
        for (int r = 0; r < 5; r++)
        {
            s.RowTop[r] = y;
            s.RowBottom[r] = y - h[r];
            float mid = y - h[r] * .5f;
            s.Cells[r, 0].Box.transform.position = new Vector3(f.x - GsDictColW + GsDictPad, mid, f.z - .1f);
            s.Cells[r, 1].Box.transform.position = new Vector3(f.x + GsDictPad, mid, f.z - .1f);
            y -= h[r];
        }
    }

    // ---- the frame loop ------------------------------------------------------------------------------------------------

    IEnumerator GsWorldLoop(GsScene s)
    {
        while (s == gsWorld && s.Root != null)
        {
            GsUpdate(s);
            yield return null;
        }
    }

    void GsUpdate(GsScene s)
    {
        // every parameter, every frame (a key never read would jump on its first tween instead of easing)
        float qv = Tw("gs.q", 49f), points = Tw("gs.points", 0f), rings = Tw("gs.rings", 0f), pole = Tw("gs.pole", 0f);
        float bars = Tw("gs.bars", 0f), fill = Tw("gs.fill", 0f), result = Tw("gs.result", 0f);
        float demo = Tw("gs.demo", 0f), m = Tw("gs.m", 1f);
        float chain = Tw("gs.chain", 0f), links = Tw("gs.links", 0f), twist = Tw("gs.twist", 0f), won = Tw("gs.won", 0f);
        float claim = Tw("gs.claim", 0f), dict = Tw("gs.dict", 0f);

        Vector3 o = GrhStackOrigin;
        GsZoom(s, o);
        int q = qv < 100f ? 49 : 169;
        if (q != s.Q) GsField(s, q, o);
        // each piece only while its group stands (exp:clearchild may take one away)
        if (s.NecklaceG != null) GsNecklace(s, points);
        if (s.InfG != null) GsInfinity(s, o, points);
        if (s.RingsG != null) GsRings(s, points, rings);
        if (s.PoleG != null) GsPole(s, o, pole);
        if (s.BarZG != null) GsZeroBar(s, o, bars, fill);
        if (s.BarPG != null)
        {
            GsFade(s.BarP, ref s.FadeBarP, Mathf.Clamp01(bars));
            GsShow(s.BarPTag, Mathf.Clamp01(bars));
        }

        if (s.ResultG != null) GsShow(s.Result, Mathf.Clamp01(result));
        if (s.DemoG != null) GsDemo(s, o, demo, m);
        if (s.ChainG != null) GsChain(s, o, chain, links, twist);
        if (s.WonG != null) GsWon(s, o, won, links);
        if (s.ClaimG != null) GsShow(s.Claim, Mathf.Clamp01(claim));
        if (s.DictG != null) GsDict(s, dict);
    }

    /// <summary>
    /// Line widths follow the zoom a little (as SqUpdate's): from the camera's distance to the picture it looks at, changed
    /// only when that moves by more than 6 %, so the drift of the camera does not rebuild the meshes every frame.
    /// </summary>
    void GsZoom(GsScene s, Vector3 o)
    {
        Camera cam = Camera.main;
        float dist = float.MaxValue;
        if (cam != null)
        {
            Vector3 cp = cam.transform.position, fwd = cam.transform.forward;
            foreach (Vector3 f in GsFocus) dist = Mathf.Min(dist, Vector3.Distance(cp, o + f));
            if (fwd.z > .2f)
            {
                // where the view meets the page, when that is inside this world
                float along = (o.z - cp.z) / fwd.z;
                Vector3 hit = cp + fwd * along;
                if (along > 0f && hit.x > o.x - 60f && hit.x < o.x + 280f && Mathf.Abs(hit.y - o.y) < 120f) dist = Mathf.Min(dist, along);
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

    /// <summary>
    /// The field F_q (q = r²): its curve's finite points counted, Bombieri's auxiliary function's pole at infinity, the bound
    /// it gives, the necklace laid out and every label that quotes them.
    /// </summary>
    void GsField(GsScene s, int q, Vector3 o)
    {
        int r = Mathf.RoundToInt(Mathf.Sqrt(q));
        s.Q = q;
        s.R = r;
        s.N = GsAffinePoints(r);
        // Bombieri: F = Σ f_i^r·g_i^q = (Σ f_i·g_i^r)^r, f_i in L(A·P∞) with A = r − 1, g_i in L(B·P∞) with B the least
        // such that A·B > r·A + B. On a curve of genus 1 dim L(k·P∞) = k, so the A·B products f^r·g cannot be independent in
        // L((r·A + B)·P∞): some Σ f_i^r·g_i = 0, and with it F ≠ 0 vanishes at every finite point (there g^q = g), r times
        // over as an r-th power. Its only pole is at P∞, of order at most r·A + q·B
        s.A = r - 1;
        s.B = 1;
        while (s.A * s.B <= r * s.A + s.B) s.B++;
        s.PoleOrder = r * s.A + q * s.B;
        // as many zeros as poles: (N − 1)·r ≤ pole, so N ≤ pole / r + 1 (pole = r·(A + r·B), so the division is exact)
        s.Bound = s.PoleOrder / r + 1;
        bool small = q < 100;
        s.Hs = small ? .55f : .3f;
        s.Rr = small ? .75f : .4f;
        s.Dot = small ? .45f : .28f;
        if (s.Pts.Length != s.N) s.Pts = new Vector3[s.N];
        Vector3 c = o + new Vector3(0f, GsNeckY, 0f);
        for (int k = 0; k < s.N; k++)
        {
            // clockwise from the top
            float th = k * (Mathf.PI * 2f / s.N);
            s.Pts[k] = c + new Vector3(Mathf.Sin(th), Mathf.Cos(th), 0f) * GsNeckR;
        }

        string rs = r.ToString(CultureInfo.InvariantCulture), pole = GrhNum(s.PoleOrder);
        if (s.RingsTag?.Box != null)
        {
            s.RingsTag.Box.TextField.text = $"√q = {rs} rings:  a zero {rs} times over";
            GsFit(s.RingsTag, 14f, 36f);
            // above the top point's stack: clear of its rings in a flat view and in an oblique one
            s.RingsTag.Box.transform.position = s.Pts[0] + Vector3.back * (r * s.Hs) + new Vector3(0f, s.Rr + .7f + 1.2f * GsHalf(14f), 0f);
        }

        if (s.PoleTag?.Box != null)
        {
            s.PoleTag.Box.TextField.text = $"pole at ∞:  order ≤ {pole}";
            GsFit(s.PoleTag, 15f, 22f);
        }

        if (s.BarPTag?.Box != null)
        {
            s.BarPTag.Box.TextField.text = $"pole at ∞:  ≤ {pole}";
            GsFit(s.BarPTag, 15f, 40f);
        }

        if (s.Result?.Box != null)
        {
            // the font has no ⇒: the implication is written with →
            s.Result.Box.TextField.text = $"{s.N} × {rs} ≤ {pole}   →   N ≤ {GrhNum(s.Bound)}   (true count: {GrhNum(s.N + 1)})\n" +
                                          "for any genus g:  N ≤ q + 1 + (2g + 1)√q   (Bombieri, 1973);  this curve:  q + 3√q";
            GsFit(s.Result, 14f, 44f);
        }

        s.Zeros = -1;
    }

    // ---- P1: the necklace, its stacks, the pole, the count ---------------------------------------------------------------

    void GsNecklace(GsScene s, float points)
    {
        float shown = Mathf.Clamp01(points) * s.N;
        long sig = GsMix(GsMix(GsSeed, s.Q), GsKey(shown));
        if (sig == s.SigDots) return;
        s.SigDots = sig;
        s.Dots.Begin();
        int last = Mathf.Min(s.N, Mathf.CeilToInt(shown));
        for (int k = 0; k < last; k++)
            GsDot(s.Dots, s.Pts[k], s.Dot, new Color(GsWhite.r, GsWhite.g, GsWhite.b, Mathf.Clamp01(shown - k)));
        s.Dots.End();
    }

    void GsInfinity(GsScene s, Vector3 o, float points)
    {
        float a = Mathf.Clamp01(points * 12f);
        long sig = GsMix(GsMix(GsSeed, GsKey(a)), GsKey(s.W));
        if (sig != s.SigInf)
        {
            s.SigInf = sig;
            s.Inf.Begin();
            if (a > .002f)
                GsOval(s.Inf, o + new Vector3(0f, GsNeckY, -.05f), Vector3.right * GsInfR, Vector3.up * GsInfR, GsCircle32,
                    new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, a), s.W * 1.3f);
            s.Inf.End();
        }

        GsShow(s.InfTag, a);
    }

    void GsRings(GsScene s, float points, float rings)
    {
        float shown = Mathf.Clamp01(points) * s.N, h = Mathf.Clamp(rings, 0f, s.R);
        int kFull = Mathf.Min(s.N, Mathf.FloorToInt(shown)), jFull = Mathf.Min(s.R, Mathf.FloorToInt(h));
        // a ring's wire follows the zoom only when close (else it is a fixed fraction of the ring), so the 40 000 segments
        // of F_169's stacks are rebuilt only when a ring completes
        float w = Mathf.Min(s.W * .8f, s.Rr * .16f);
        Vector3 u = Vector3.right * s.Rr, v = Vector3.up * s.Rr;
        long sigFull = GsMix(GsMix(GsMix(GsMix(GsSeed, s.Q), kFull), jFull), GsKey(w));
        if (sigFull != s.SigFull)
        {
            s.SigFull = sigFull;
            s.RingsFull.Begin();
            for (int k = 0; k < kFull; k++)
                for (int j = 1; j <= jFull; j++)
                    GsOval(s.RingsFull, s.Pts[k] + Vector3.back * (j * s.Hs), u, v, GsCircle16, GrhGold, w);
            s.RingsFull.End();
        }

        long sigTop = GsMix(GsMix(GsMix(GsMix(GsSeed, s.Q), GsKey(shown)), GsKey(h)), GsKey(w));
        if (sigTop != s.SigTop)
        {
            s.SigTop = sigTop;
            s.RingsTop.Begin();
            // the ring growing on every point already shown in full
            float fa = h - jFull;
            if (jFull < s.R && fa > .002f)
            {
                Color c = new(GrhGold.r, GrhGold.g, GrhGold.b, fa);
                for (int k = 0; k < kFull; k++) GsOval(s.RingsTop, s.Pts[k] + Vector3.back * ((jFull + 1) * s.Hs), u, v, GsCircle16, c, w);
            }

            // the point now appearing, with its stack so far
            float pa = shown - kFull;
            if (kFull < s.N && pa > .002f)
            {
                int top = Mathf.Min(s.R, Mathf.CeilToInt(h));
                for (int j = 1; j <= top; j++)
                    GsOval(s.RingsTop, s.Pts[kFull] + Vector3.back * (j * s.Hs), u, v, GsCircle16,
                        new Color(GrhGold.r, GrhGold.g, GrhGold.b, pa * Mathf.Clamp01(h - (j - 1))), w);
            }

            s.RingsTop.End();
        }

        // "√q = r rings" as the first ring completes on the top point
        GsShow(s.RingsTag, Mathf.Clamp01((h - .75f) * 2f) * Mathf.Clamp01(shown));
    }

    void GsPole(GsScene s, Vector3 o, float pole)
    {
        float p = Mathf.Clamp01(pole);
        long sig = GsMix(GsMix(GsSeed, GsKey(p, 10000f)), GsKey(s.W));
        if (sig != s.SigPole)
        {
            s.SigPole = sig;
            s.Pole.Begin();
            if (p > .001f)
            {
                Vector3 c = o + new Vector3(0f, GsNeckY, 0f);
                float top = GsPoleH * p, a = Mathf.Clamp01(p * 10f), step = GsPoleH / GsPoleRings;
                s.Pole.Seg(c, c + Vector3.back * top, new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, a), s.W * 2.2f);
                // its rings, each appearing as the column's top passes it
                for (int i = 0; i < GsPoleRings; i++)
                {
                    float hi = (i + .5f) * step, ra = Mathf.Clamp01((top - hi) / step + .5f) * a;
                    if (ra <= .002f) break;
                    GsOval(s.Pole, c + Vector3.back * hi, Vector3.right * GsPoleRingR, Vector3.up * GsPoleRingR, GsCircle24,
                        new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, ra), s.W * .7f);
                }
            }

            s.Pole.End();
        }

        GsShow(s.PoleTag, Mathf.Clamp01((p - .6f) / .4f));
    }

    void GsZeroBar(GsScene s, Vector3 o, float bars, float fill)
    {
        float b = Mathf.Clamp01(bars), f = Mathf.Clamp01(fill);
        GsFade(s.BarZ, ref s.FadeBarZ, b);
        long sig = GsMix(GsMix(GsSeed, s.Q), GsKey(f, 10000f));
        if (sig != s.SigBarZ)
        {
            s.SigBarZ = sig;
            // the zeros, n stacks of r, against the pole's order (the cyan bar's full length)
            float len = GsBarLen * (s.N * s.R / (float)s.PoleOrder) * f;
            s.BarZ.Begin();
            if (len > .01f)
                s.BarZ.Quad(o + new Vector3(GsBarX, GsBarZerosY - GsBarHalf, 0f), o + new Vector3(GsBarX + len, GsBarZerosY - GsBarHalf, 0f),
                    o + new Vector3(GsBarX + len, GsBarZerosY + GsBarHalf, 0f), o + new Vector3(GsBarX, GsBarZerosY + GsBarHalf, 0f),
                    new Color(GrhGold.r, GrhGold.g, GrhGold.b, .9f));
            s.BarZ.End();
        }

        // the count as the stacks come in: k stacks of r rings, so the sum on the label is always true
        int k = Mathf.RoundToInt(s.N * f);
        if (k != s.Zeros && s.BarZTag?.Box != null)
        {
            s.Zeros = k;
            s.BarZTag.Box.TextField.text = $"zeros:  {GrhNum(k)} × {s.R} = {GrhNum(k * s.R)}";
        }

        GsShow(s.BarZTag, b);
    }

    // ---- P2: a zero of multiplicity m ------------------------------------------------------------------------------------

    void GsDemo(GsScene s, Vector3 o, float demo, float m)
    {
        float a = Mathf.Clamp01(demo), mm = Mathf.Clamp(m, 1f, 8f);
        GsFade(s.DemoAxis, ref s.FadeAxis, a);
        GsFade(s.DemoCurve, ref s.FadeCurve, a);
        long sig = GsMix(GsMix(GsSeed, GsKey(mm, 10000f)), GsKey(s.W));
        if (sig != s.SigDemo)
        {
            s.SigDemo = sig;
            Vector3 d = o + new Vector3(GsDemoX, 0f, 0f);
            float half = GsDemoRange * GsDemoScale + 1.5f;
            s.DemoAxis.Begin();
            s.DemoAxis.Seg(d + new Vector3(-half, 0f, 0f), d + new Vector3(half, 0f, 0f), new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .9f), s.W * .9f);
            s.DemoAxis.End();
            // the curves for the whole m either side, blended by the fraction
            int m0 = Mathf.Clamp(Mathf.FloorToInt(mm), 1, 7);
            float f = Mathf.Clamp01(mm - m0);
            float[] y0 = s.DemoY[m0], y1 = s.DemoY[m0 + 1];
            s.DemoCurve.Begin();
            Vector3 prev = default;
            for (int i = 0; i < GsDemoSamples; i++)
            {
                float x = Mathf.Lerp(-GsDemoRange, GsDemoRange, i / (GsDemoSamples - 1f));
                Vector3 p = d + new Vector3(x * GsDemoScale, Mathf.Lerp(y0[i], y1[i], f), -.05f);
                if (i > 0) s.DemoCurve.Seg(prev, p, GsWhite, s.W * 1.5f);
                prev = p;
            }

            GsDot(s.DemoCurve, d + Vector3.back * .1f, .6f, GrhGold);
            s.DemoCurve.End();
        }

        // each label as m reaches it; the latest bright, the earlier ones dimmed
        float l2 = Mathf.Clamp01((mm - 1.5f) * 2f), l7 = Mathf.Clamp01((mm - 6.5f) * 2f);
        GsShow(s.MTags[0], a * (1f - .65f * l2));
        GsShow(s.MTags[1], a * l2 * (1f - .65f * l7));
        GsShow(s.MTags[2], a * l7);
        GsShow(s.Caption, a);
    }

    // ---- P3: the note's chain of theta lifts -----------------------------------------------------------------------------

    static Vector3 GsLinkCentre(Vector3 b, float j) => b + new Vector3(0f, GsLinkFirst + j * GsLinkPitch, 0f);

    void GsChain(GsScene s, Vector3 o, float chain, float links, float twist)
    {
        float a = Mathf.Clamp01(chain), n = Mathf.Clamp(links, 0f, GsMaxLinks);
        Vector3 b = o + new Vector3(GsChainX, GsBaseY, 0f);
        GsFade(s.Chain, ref s.FadeChain, a);
        long sig = GsMix(GsMix(GsMix(GsSeed, GsKey(n, 10000f)), GsKey(twist, 100f)), GsKey(s.W));
        if (sig != s.SigChain)
        {
            s.SigChain = sig;
            s.Chain.Begin();
            float psi = twist * Mathf.Deg2Rad;
            Vector3 v = Vector3.up * GsLinkRy;
            int count = Mathf.CeilToInt(n);
            for (int j = 0; j < count; j++)
            {
                float la = Mathf.Clamp01(n - j);
                if (la <= .002f) continue;
                // the even links across the page, the odd ones turned a quarter turn about the vertical (through the page)
                float phi = psi + (j % 2 == 1 ? Mathf.PI * .5f : 0f);
                Vector3 u = new Vector3(Mathf.Cos(phi), 0f, -Mathf.Sin(phi)) * GsLinkRx;
                GsOval(s.Chain, GsLinkCentre(b, j), u, v, GsCircle32, new Color(GsLinkCol.r, GsLinkCol.g, GsLinkCol.b, la), s.W * 1.3f);
            }

            // the base: the prime sum, a gold dot inside the first link
            GsDot(s.Chain, b + Vector3.back * .05f, .5f, GrhGold);
            // ⋮ after the first four names (the font has no ⋮: three dots), sliding up as the chain grows
            float dots = Mathf.Clamp01(n - 4f);
            if (dots > .002f)
            {
                float y = GsLinkCentre(b, 4f + Mathf.Max(0f, n - 6f) * .5f).y, x = o.x + GsChainX + GsLinkRx + 1.75f;
                for (int i = -1; i <= 1; i++) GsDot(s.Chain, new Vector3(x, y + i * .62f, b.z - .1f), .15f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, dots));
            }

            s.Chain.End();
            // the last link's name rides on the newest link
            if (s.LastLink?.Box != null)
            {
                Vector3 p = s.LastLink.Box.transform.position;
                s.LastLink.Box.transform.position = new Vector3(p.x, GsLinkCentre(b, Mathf.Max(5f, n - 1f)).y, p.z);
            }
        }

        for (int j = 0; j < 4; j++) GsShow(s.LinkTags[j], a * Mathf.Clamp01(n - j));
        GsShow(s.LastLink, a * Mathf.Clamp01((n - 5.75f) * 4f));
        GsShow(s.BaseTag, a);
    }

    void GsWon(GsScene s, Vector3 o, float won, float links)
    {
        float a = Mathf.Clamp01(won), n = Mathf.Clamp(links, 0f, GsMaxLinks);
        GsFade(s.Won, ref s.FadeWon, a);
        float w = Mathf.Min(s.W * .8f, GsWonR * .16f);
        long sig = GsMix(GsMix(GsSeed, GsKey(n, 10000f)), GsKey(w));
        if (sig != s.SigWon)
        {
            s.SigWon = sig;
            Vector3 c = o + new Vector3(GsChainX + GsWonDx, GsBaseY, 0f);
            s.Won.Begin();
            GsDot(s.Won, c, .45f, GsWhite);
            // one ring per lift: ring j comes with link j (U(X_j−1) → U(X_j)), so m lifts make m rings
            int count = Mathf.CeilToInt(n);
            for (int j = 1; j < count; j++)
            {
                float ra = Mathf.Clamp01(n - j);
                if (ra <= .002f) break;
                GsOval(s.Won, c + Vector3.back * (j * GsWonHs), Vector3.right * GsWonR, Vector3.up * GsWonR, GsCircle16,
                    new Color(GrhGold.r, GrhGold.g, GrhGold.b, ra), w);
            }

            s.Won.End();
        }

        GsShow(s.WonTag, a);
    }

    // ---- P4: the dictionary --------------------------------------------------------------------------------------------

    void GsDict(GsScene s, float dict)
    {
        for (int r = 0; r < 5; r++) s.RowAlpha[r] = Mathf.Clamp01((dict - r - .5f) * 2f);
        long sig = GsMix(GsMix(GsSeed, GsKey(dict, 1000f)), GsKey(s.W));
        if (sig != s.SigDict)
        {
            s.SigDict = sig;
            float x0 = GrhStackOrigin.x + GsDictX, z = GrhStackOrigin.z - .02f;
            s.Rules.Begin();
            for (int r = 0; r < 5; r++)
            {
                float ra = s.RowAlpha[r];
                if (ra <= .002f) continue;
                // the column rule down each row as it comes; under the header a stronger rule, between rows a faint one
                s.Rules.Seg(new Vector3(x0, s.RowTop[r], z), new Vector3(x0, s.RowBottom[r], z), new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .7f * ra), s.W * .6f);
                if (r == 0)
                    s.Rules.Seg(new Vector3(x0 - GsDictColW, s.RowBottom[0], z), new Vector3(x0 + GsDictColW, s.RowBottom[0], z),
                        new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .9f * ra), s.W * .8f);
                else
                    s.Rules.Seg(new Vector3(x0 - GsDictColW, s.RowTop[r], z), new Vector3(x0 + GsDictColW, s.RowTop[r], z),
                        new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .5f * ra), s.W * .6f);
            }

            s.Rules.End();
        }

        for (int r = 0; r < 5; r++)
        {
            GsShow(s.Cells[r, 0], s.RowAlpha[r]);
            GsShow(s.Cells[r, 1], s.RowAlpha[r]);
        }
    }

    // ---- callouts and verbs --------------------------------------------------------------------------------------------

    /// <summary>
    /// A point for exp:callgrh:stacks/PART, as drawn now (lifted toward the camera): point:J (the top of point J's stack, J = 0
    /// at the top of the necklace), top (= point:0), inf (P∞), pole (the column's top), zerobar (the gold bar's right end),
    /// polebar (the cyan bar's right end), result, necklace, demo, demo/root, chain/link:J (the top of link J), chain/base,
    /// chain/top (the newest link), chain/won (the top of the won stack), claim, dict, dict:R (row R's right cell, R = 0 for
    /// the header … 4) and dict/left:R. The index may follow ':', '/' or nothing (point:3, point/3, point3), since an
    /// action's target cannot hold ':'.
    /// </summary>
    Vector3 GrhStacksPoint(string part)
    {
        Vector3 o = GrhStackOrigin, lift = Vector3.back * .1f;
        GsScene s = gsWorld;
        string p = (part ?? "").Trim().ToLowerInvariant();
        int k = p.Length;
        while (k > 0 && char.IsDigit(p[k - 1])) k--;
        int idx = k < p.Length && int.TryParse(p.Substring(k), NumberStyles.Integer, CultureInfo.InvariantCulture, out int iv) ? iv : -1;
        string name = p.Substring(0, k).TrimEnd(':', '/', '#', '=', ' ', '.');
        if (s == null || s.Pts.Length == 0) return o;

        Vector3 c = o + new Vector3(0f, GsNeckY, 0f), b = o + new Vector3(GsChainX, GsBaseY, 0f);
        float n = Mathf.Clamp(Tw("gs.links", 0f), 0f, GsMaxLinks);
        Vector3 Stack(int j) => s.Pts[Mathf.Clamp(j, 0, s.N - 1)] + Vector3.back * (Mathf.Clamp(Tw("gs.rings", 0f), 0f, s.R) * s.Hs) + lift;
        Vector3 LinkTop(int j) => GsLinkCentre(b, Mathf.Clamp(j, 0, GsMaxLinks - 1)) + Vector3.up * GsLinkRy + lift;
        Vector3 Cell(int r, int col)
        {
            r = Mathf.Clamp(r < 0 ? 0 : r, 0, 4);
            return new Vector3(o.x + GsDictX + (col == 0 ? -.5f : .5f) * GsDictColW, (s.RowTop[r] + s.RowBottom[r]) * .5f, o.z) + lift;
        }

        switch (name)
        {
            case "point": return Stack(idx < 0 ? 0 : idx);
            case "top": return Stack(0);
            case "inf":
            case "infinity": return c + lift;
            case "pole": return c + Vector3.back * (GsPoleH * Mathf.Clamp01(Tw("gs.pole", 0f))) + lift;
            case "zerobar":
                return o + new Vector3(GsBarX + GsBarLen * (s.N * s.R / (float)s.PoleOrder) * Mathf.Clamp01(Tw("gs.fill", 0f)), GsBarZerosY, 0f) + lift;
            case "polebar": return o + new Vector3(GsBarX + GsBarLen, GsBarPoleY, 0f) + lift;
            case "result": return s.Result?.Box != null ? s.Result.Box.transform.position + lift : o;
            case "necklace":
            case "centre": return c + lift;
            case "demo": return o + new Vector3(GsDemoX, 0f, 0f) + lift;
            case "demo/root":
            case "root": return o + new Vector3(GsDemoX, 0f, 0f) + lift;
            case "chain/link":
            case "link": return LinkTop(idx < 0 ? 0 : idx);
            case "chain/base":
            case "base": return b + lift;
            case "chain/top": return LinkTop(Mathf.Max(0, Mathf.CeilToInt(n) - 1));
            case "chain/won":
            case "won": return b + new Vector3(GsWonDx, 0f, 0f) + Vector3.back * (Mathf.Clamp(Mathf.Ceil(n) - 1f, 0f, GsMaxLinks - 1) * GsWonHs) + lift;
            case "chain":
                return GsLinkCentre(b, (GsMaxLinks - 1) * .5f) + lift;
            case "chain/claim":
            case "claim": return s.Claim?.Box != null ? s.Claim.Box.transform.position + lift : o;
            case "dict": return idx < 0 ? o + new Vector3(GsDictX, 0f, 0f) + lift : Cell(idx, 1);
            case "dict/right": return Cell(idx < 0 ? 1 : idx, 1);
            case "dict/left": return Cell(idx < 0 ? 1 : idx, 0);
        }

        return o;
    }

    /// <summary>The stacks world's own verbs: exp:grh:stacksflare:PART[:RADIUS[:SECONDS]] (a flare at a callout part).</summary>
    bool GrhStacksCommand(string verb, string[] args)
    {
        switch (verb)
        {
            case "stacksflare":
            {
                string part = args != null && args.Length > 0 && args[0].Length > 0 ? args[0] : "top";
                float radius = args != null && args.Length > 1 && float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float rv) ? rv : 1.6f;
                float secs = args != null && args.Length > 2 && float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float sv) ? sv : 1.6f;
                Flare(GrhStacksPoint(part), radius, secs);
                return true;
            }
        }

        return false;
    }

    // ---- helpers -------------------------------------------------------------------------------------------------------

    /// <summary>
    /// The affine points of y² = x³ + 1 over F_{p²}, built as F_p[t]/(t² − d) with d a non-square mod p: first how many y
    /// square to each value, then the points are Σ_x #{y : y² = x³ + 1}. (47 for p = 7, 191 for p = 13; with P∞, 48 and 192,
    /// as p² + 1 − (α² + ᾱ²) gives.)
    /// </summary>
    static int GsAffinePoints(int p)
    {
        int d = 2;
        while (GsPowMod(d, (p - 1) / 2, p) != p - 1) d++;
        int q = p * p;
        int[] roots = new int[q];
        for (int y = 0; y < q; y++) roots[GsMulF(y, y, p, d)]++;
        int count = 0;
        for (int x = 0; x < q; x++)
        {
            int x3 = GsMulF(GsMulF(x, x, p, d), x, p, d);
            count += roots[(x3 % p + 1) % p + p * (x3 / p)];
        }

        return count;
    }

    /// <summary>(a₀ + a₁t)(b₀ + b₁t) in F_p[t]/(t² − d), an element a₀ + a₁t stored as a₀ + p·a₁.</summary>
    static int GsMulF(int a, int b, int p, int d)
    {
        int a0 = a % p, a1 = a / p, b0 = b % p, b1 = b / p;
        return (a0 * b0 + a1 * b1 % p * d) % p + p * ((a0 * b1 + a1 * b0) % p);
    }

    static int GsPowMod(int b, int e, int m)
    {
        int r = 1;
        b %= m;
        for (; e > 0; e >>= 1, b = b * b % m)
            if ((e & 1) == 1) r = r * b % m;
        return r;
    }

    static Vector3[] GsUnitCircle(int sides)
    {
        Vector3[] c = new Vector3[sides + 1];
        for (int i = 0; i <= sides; i++)
        {
            float a = i % sides * (Mathf.PI * 2f / sides);
            c[i] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
        }

        return c;
    }

    /// <summary>A closed loop c + u·cos a + v·sin a, drawn as segments through the precomputed unit circle.</summary>
    static void GsOval(LiveMesh m, Vector3 c, Vector3 u, Vector3 v, Vector3[] unit, Color col, float w)
    {
        Vector3 prev = c + u * unit[0].x + v * unit[0].y;
        for (int i = 1; i < unit.Length; i++)
        {
            Vector3 p = c + u * unit[i].x + v * unit[i].y;
            m.Seg(prev, p, col, w);
            prev = p;
        }
    }

    /// <summary>A dot: an octahedron of half-size h (as ExpPointCloud's), as eight triangles.</summary>
    static void GsDot(LiveMesh m, Vector3 p, float h, Color col)
    {
        for (int f = 0; f < GsOctaFaces.Length; f += 3)
        {
            Vector3 a = p + GsOctaDirs[GsOctaFaces[f]] * h, b = p + GsOctaDirs[GsOctaFaces[f + 1]] * h, d = p + GsOctaDirs[GsOctaFaces[f + 2]] * h;
            m.Quad(a, b, d, d, col);
        }
    }

    static long GsMix(long h, long v) => unchecked((h ^ v) * 1099511628211L);
    static long GsKey(float v, float per = 1000f) => (long)Mathf.Round(v * per);

    /// <summary>Half the height of a one-line label of this size (about .6 em, an em being size/10 units, × LabelBoost).</summary>
    static float GsHalf(float size) => .06f * size * LabelBoost;

    GsLabel GsTag(Transform g, string text, Vector3 pos, float size, Color col, TextAlignmentOptions align = TextAlignmentOptions.Center)
    {
        TextBox t = ExpLabelWide(g, text, pos, size, col, align);
        Outline(t.TextField);
        return new GsLabel { Box = t };
    }

    /// <summary>Size a one-line (or \n-broken) label at <paramref name="size"/>, shrunk if its widest line is over maxW units.</summary>
    static void GsFit(GsLabel l, float size, float maxW)
    {
        if (l?.Box == null) return;
        TMP_Text t = l.Box.TextField;
        t.fontSize = size * LabelBoost;
        float w = t.GetPreferredValues().x;
        if (w > maxW) t.fontSize = size * LabelBoost * maxW / w;
    }

    /// <summary>A label's alpha; inactive when faded out. Written only on a change, so an exp:mute or exp:focus holds.</summary>
    static void GsShow(GsLabel l, float a)
    {
        if (l?.Box == null) return;
        bool on = a > .01f;
        if (on != l.On)
        {
            l.On = on;
            l.Box.gameObject.SetActive(on);
        }

        if (!on || Mathf.Abs(a - l.Alpha) <= .002f) return;
        l.Alpha = a;
        l.Box.TextField.alpha = a;
    }

    /// <summary>A whole mesh's alpha through its tint (no rebuild); its renderer off while it is invisible.</summary>
    static void GsFade(LiveMesh m, ref float cache, float a)
    {
        if (m?.Renderer == null || Mathf.Abs(a - cache) <= .002f) return;
        cache = a;
        Factory.SetColor(m.Renderer, new Color(1f, 1f, 1f, a));
        m.Renderer.enabled = a > .002f;
    }
}
