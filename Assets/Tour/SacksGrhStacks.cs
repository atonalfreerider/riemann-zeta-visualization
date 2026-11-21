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
///   P2, round O + (70, 0)   a polynomial and its roots, x^m·(1 − x²) = x^m − x^(m+2): m = 1 crosses three times, 2 touches
///                           at 0, 7 lies flat there; a stack of rings on every root, one per repeat, so the rings add up to
///                           the degree m + 2 (roots never outnumber the degree)
///   P3, round O + (140, 0)  the note's chain of theta lifts U(X₀) → U(X₁) → … → U(X_m) rising from the prime sum: each link
///                           a box of beads, one bead per dimension of the space X_j (a small arrow: the group turns them all
///                           together), each lift a θ arrow up to a box with a new violet block of beads (π → π + μ_j[t]); beside
///                           its base the multiplicity the lifts win, one ring per lift (the note's claim, not established).
///                           Under it, round O + (140, −40), U(1) and U(2): one arrow turning; two turning and trading length
///   P4, round O + (215, 0)  the dictionary between the finite field and the whole numbers, row by row
///   P5, round O + (70, −50) the field of 7 elements as a 7-hour clock: 3, 3², …, 3⁷ hop round it back to 3 (c⁷ = c), and under
///                           it Pascal's row 7, whose middle numbers are all multiples of 7 and vanish on the clock:
///                           (a + b)⁷ = a⁷ + b⁷
/// Parameters (exp:tw; every one is read every frame):
///   gs.q       49 (default) or 169 (values below 100 mean 49): the field; the necklace and its numbers are rebuilt when it
///              changes
///   gs.points  0 … 1: the n finite points appear one by one, clockwise from the top (P∞ and its label fade in at the start)
///   gs.rings   0 … √q: every point's stack grows ring by ring (the last ring fades in with the fraction); the label above the
///              top point says "a zero at every point: one ring each" from the first ring, and "a 7th power: 7 rings, …"
///              (r for 7) from 1.6 on
///   gs.necktag 0 … 1: what the points are, under the necklace (it gives way as gs.bars comes in)
///   gs.pole    0 … 1: the pole at infinity: a column out of the page wound with 24 rings grows; its order fades in at the top
///   gs.bars    0 … 1: the two bars and their labels
///   gs.fill    0 … 1: the gold bar fills toward n·√q/pole of the cyan one; its label counts the stacks in, k × √q = k√q
///   gs.result  0 … 1: the inequality, the bound it gives against the true count, and Bombieri's general bound
///   gs.demo    0 … 1: P2;  gs.m 1 … 7 (default 1): the middle root's multiplicity (between whole m the curves are blended)
///   gs.droots  0 … 1: P2's rings on its roots (one on −1, one on 1, m on 0)
///   gs.chain   0 … 1: P3;  gs.links 0 … 12: the links built: link j (0 … 3 drawn in full) is built as gs.links runs from j to
///              j + 1: its θ arrow up from link j − 1, the old beads rising into it, the new block, then its box and name;
///              from 4 on, "⋮" and the last link U(X_m)
///   gs.twist   kept for old scripts (unused)
///   gs.won     0 … 1: the stack of multiplicity won beside the chain's base, one ring per lift (per link after the first)
///   gs.claim   0 … 1: the note's claim above the chain
///   gs.u       0 … 2: under the chain, U(1) (0 … 1: a circle and one arrow) and U(2) (1 … 2: a second arrow; the two trade
///              length, |z₁|² + |z₂|² fixed);  gs.uturn: the turn (radians, any real)
///   gs.dict    0 … 5: P4: the header (from .5) and rows 1 … 4 (row r from r + .5), each fading in over half a unit
///   gs.clock   0 … 1: P5, the 7-hour clock;  gs.hop 1 … 7 (default 1): the hand on 3^k mod 7, hopping k = 1 … 7 (the hops
///              drawn as chords), "3^k = … → hour h" under the clock, "c⁷ = c for every hour" at 7
///   gs.hoptag  (1): the hop's readout and "c⁷ = c" (0 hides them, keeping the clock)
///   gs.pascal  0 … 2: under the clock, Pascal's row 7 (0 … 1), its middle numbers turning to 0 (1 … 1.6) and
///              "(a + b)⁷ = a⁷ + b⁷" (1.5 … 2)
/// Verb: exp:grh:stacksflare:PART[:RADIUS[:SECONDS]], a white flare at a callout part. Callouts: exp:callgrh:stacks/PART
/// (GrhStacksPoint; an action cannot carry ':' inside its target, so write point/3 for point:3). Groups, one per piece that
/// exp:mute, exp:focus and exp:pulse may take by name: "GRH Stacks necklace", "GRH Stacks inf", "GRH Stacks rings",
/// "GRH Stacks pole", "GRH Stacks bar zeros", "GRH Stacks bar pole", "GRH Stacks result", "GRH Stacks demo",
/// "GRH Stacks chain", "GRH Stacks won", "GRH Stacks claim", "GRH Stacks dict", "GRH Stacks u", "GRH Stacks clock",
/// "GRH Stacks pascal" (and the empty "GRH Stacks" that keeps the frame loop alive). Callout parts added with the
/// construction panels: rootl, rootr, rootstack (P2's roots −1, 1 and the stack on 0), block=J (link J's new block),
/// u1, u2, u (U(1), U(2)), clock, hour=H, hand (the hand's tip now), pascal, pascal=I.
/// </summary>
public partial class SacksSpiral
{
    // ---- layout, in world units from O; the page is the XY plane ---------------------------------------------------------
    // P1: the necklace's centre O + (0, GsNeckY) and radius, P∞'s marker, the pole's column and its rings, the two bars
    const float GsNeckY = 2f, GsNeckR = 18f, GsInfR = 1.3f, GsPoleH = 14f, GsPoleRingR = 1f;
    const int GsPoleRings = 24;
    const float GsBarX = -22f, GsBarLen = 44f, GsBarZerosY = -25f, GsBarPoleY = -30f, GsBarHalf = 1f;
    // P2: x^m·(1 − x²) for |x| ≤ 1.12, 15 units per unit across, each m scaled to ±9 units; its rings (out of the page)
    const float GsDemoX = 70f, GsDemoRange = 1.12f, GsDemoScale = 15f, GsDemoHalfY = 9f, GsDemoHs = .9f, GsDemoRr = 1.3f;
    const int GsDemoSamples = 241;
    // P3: link j (j = 0 … 3) is a bar of j + 1 blocks, GsBlockW wide and GsBoxH tall, left-aligned at x = GsChainX +
    // GsBarLeft and centred GsLinkFirst + j·GsLinkPitch above the base y; the last link, U(X_m), GsLinkTopGap above link 3,
    // is π, μ₁, μ₂, a gap and μ_m (GsTopW wide). The base (the prime sum) sits under the π column. No sizes are given in
    // the note, so the blocks are drawn alike: a picture of "π → π + μ_j[t]", not of dimensions
    const float GsChainX = 140f, GsBaseY = -16f, GsLinkRy = 1.1f, GsLinkPitch = 4f, GsLinkFirst = 3f;
    const float GsBoxH = 2.2f, GsBlockW = 3f, GsBarLeft = -7f, GsLinkTopGap = 8.5f, GsTopGapW = 1.8f;
    const float GsTopW = 4f * GsBlockW + GsTopGapW;
    const int GsDrawnLinks = 4;
    const float GsWonDx = -13f, GsWonR = .75f, GsWonHs = .55f;
    const int GsMaxLinks = 12;
    // P3's foot: U(1) and U(2), two circles either side of x = GsChainX
    const float GsUY = -40f, GsUDx = 4.2f, GsUR = 2.8f;
    // P5: the 7-hour clock (hour h at 90° − h·360°/7, clockwise from the top) and Pascal's row under it
    const float GsClockX = 70f, GsClockY = -50f, GsClockR = 8f, GsPascalGap = 3.7f;
    static readonly int[] GsHops = { 1, 3, 2, 6, 4, 5, 1, 3 };                       // 3^k mod 7, k = 0 … 7
    static readonly string[] GsHopVal = { "1", "3", "9", "27", "81", "243", "729", "2 187" };
    static readonly int[] GsPascal7 = { 1, 7, 21, 35, 35, 21, 7, 1 };
    // P4: two columns GsDictColW wide either side of x = GsDictX, the table no taller than GsDictMaxH
    const float GsDictX = 215f, GsDictColW = 25f, GsDictMaxH = 34f, GsDictPad = .9f;
    const long GsSeed = 1469598103934665603L;

    static readonly Color GsWhite = new(.93f, .94f, 1f), GsNote = new(.8f, .83f, .93f), GsLinkCol = new(1f, .92f, .72f);
    static readonly Vector3[] GsCircle16 = GsUnitCircle(16), GsCircle24 = GsUnitCircle(24), GsCircle32 = GsUnitCircle(32);
    static readonly Vector3[] GsOctaDirs = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
    static readonly int[] GsOctaFaces = { 0, 2, 4, 2, 1, 4, 1, 3, 4, 3, 0, 4, 2, 0, 5, 1, 2, 5, 3, 1, 5, 0, 3, 5 };
    // the pictures' middles, for the zoom that sets the line widths
    static readonly Vector3[] GsFocus =
    {
        new(0f, -6f, 0f), new(GsDemoX, 0f, 0f), new(GsChainX - 3f, -3f, 0f), new(GsDictX, 0f, 0f), new(GsClockX, GsClockY - 4f, 0f),
        new(GsChainX, GsUY, 0f),
    };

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
        public Transform ClockG, PascalG, UG;
        public LiveMesh Dots, Inf, RingsFull, RingsTop, Pole, BarZ, BarP, DemoAxis, DemoCurve, DemoRings, Chain, Won, Rules;
        public LiveMesh Clock, UMesh;
        public GsLabel InfTag, RingsTag, PoleTag, BarZTag, BarPTag, Result, Caption, BaseTag, LastLink, WonTag, Claim, NeckTag;
        public GsLabel ClockTitle, HopTag, Fermat, PascalTag, PascalZeroTag, Identity, U1Tag, U2Tag;
        public readonly GsLabel[] MTags = new GsLabel[3], LinkTags = new GsLabel[4], Hours = new GsLabel[7];
        public readonly GsLabel[] PascalA = new GsLabel[8], PascalB = new GsLabel[8], BlockTags = new GsLabel[5], ThetaTags = new GsLabel[4];
        public readonly GsLabel[] PiTags = new GsLabel[GsDrawnLinks];   // π again in links 1 … 3 and the last one
        public readonly GsLabel[,] Cells = new GsLabel[5, 2];
        public int RingStage = -1, HopShown = -1;
        public long SigDemoRings = long.MinValue, SigClock = long.MinValue, SigU = long.MinValue;
        public float FadeDemoRings = -1f;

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
        GsBuildClock(s, o);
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
        s.RingsTag = GsTag(s.RingsG, "", c, 14f, GrhGold); // its text and place go with the field (GsField) and the rings
        s.NeckTag = GsTag(s.NecklaceG, "", c + new Vector3(0f, -GsNeckR - 1.6f - 2f * GsHalf(14f), -.1f), 14f, GsNote);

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
        s.Result = GsTag(s.ResultG, "", o + new Vector3(0f, GsBarPoleY - GsBarHalf - .5f - 2f * GsHalf(17f), -.1f), 17f, GsWhite);
    }

    void GsBuildDemo(GsScene s, Vector3 o)
    {
        Vector3 d = o + new Vector3(GsDemoX, 0f, 0f);
        s.DemoG = ExpGroup("GRH Stacks demo").transform;
        s.DemoAxis = new LiveMesh(s.DemoG, "axis", Factory.NoGlow, -6);
        s.DemoCurve = new LiveMesh(s.DemoG, "curve", Factory.GlowIntensity, -5);
        s.DemoRings = new LiveMesh(s.DemoG, "roots", Factory.SoftGlowIntensity, -5);
        s.Caption = GsTag(s.DemoG, "a polynomial's roots, counted with repeats,\nnever outnumber its degree",
            d + new Vector3(0f, GsDemoHalfY + .9f + 2f * GsHalf(15f), -.1f), 15f, GsNote);
        GsFit(s.Caption, 15f, 40f);
        // one ring per root, a stack of m on 0: the rings add up to the degree m + 2
        string[] tags =
        {
            "x − x<sup>3</sup>:  degree 3, it crosses 3 times:  3 rings",
            "x<sup>2</sup> − x<sup>4</sup>:  degree 4, it touches at 0, a double root:  4 rings",
            "x<sup>7</sup> − x<sup>9</sup>:  degree 9, flat at 0, a root 7 times over:  9 rings",
        };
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
                double v = Math.Pow(x, m) * (1.0 - x * x);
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
        s.ChainG = ExpGroup("GRH Stacks chain").transform;
        s.Chain = new LiveMesh(s.ChainG, "links", Factory.GlowIntensity, -6);
        // each link's name right of its bar (the bars grow to the right, so the names step out with them)
        for (int j = 0; j < GsDrawnLinks; j++)
            s.LinkTags[j] = GsTag(s.ChainG, $"U(X<sub>{j}</sub>)", GsLinkLeft(o, j) + new Vector3((j + 1) * GsBlockW + 1f, 0f, -.1f), 14f,
                GsWhite, TextAlignmentOptions.Left);
        s.LastLink = GsTag(s.ChainG, "U(X<sub>m</sub>)", GsLinkLeft(o, GsDrawnLinks) + new Vector3(GsTopW + 1f, 0f, -.1f), 14f, GsWhite,
            TextAlignmentOptions.Left);
        // the blocks' names inside them: π in the first link, each new block's μ_j[t] in the link that adds it
        for (int j = 0; j <= GsDrawnLinks; j++)
        {
            string text = j == 0 ? "π" : j < GsDrawnLinks ? $"µ<sub>{j}</sub>[t]" : "µ<sub>m</sub>[t]";
            Vector3 at = j < GsDrawnLinks
                ? GsLinkLeft(o, j) + new Vector3((j + .5f) * GsBlockW, 0f, -.1f)
                : GsLinkLeft(o, GsDrawnLinks) + new Vector3(GsTopW - .5f * GsBlockW, 0f, -.1f);
            s.BlockTags[j] = GsTag(s.ChainG, text, at, 12f, GsWhite);
            GsFit(s.BlockTags[j], 12f, GsBlockW - .5f);
        }

        // π carried up: the gold block of every later link says π too (π ⊞ μ₁[t] ⊞ …)
        for (int j = 1; j <= GsDrawnLinks; j++)
            s.PiTags[j - 1] = GsTag(s.ChainG, "π", GsLinkLeft(o, j) + new Vector3(.5f * GsBlockW, 0f, -.1f), 12f, GsWhite);

        // θ beside each lift's arrow (the arrows rise on the π column)
        for (int j = 1; j <= GsDrawnLinks; j++)
        {
            Vector3 lo = GsLinkLeft(o, j - 1), hi = GsLinkLeft(o, j);
            s.ThetaTags[j - 1] = GsTag(s.ChainG, "θ", new Vector3(lo.x - .7f, .5f * (lo.y + hi.y) + (j == GsDrawnLinks ? 1.4f : 0f), lo.z - .1f), 15f,
                GsLinkCol, TextAlignmentOptions.Right);
        }

        // under the base, starting under the bars' left edge (the won stack's label sits to its left)
        s.BaseTag = GsTag(s.ChainG, "for the prime sum up to X", GsLinkLeft(o, 0) + new Vector3(0f, -GsLinkFirst - 1.3f - GsHalf(14f), -.1f),
            14f, GrhGold, TextAlignmentOptions.Left);
        GsFit(s.BaseTag, 14f, 16f);

        s.WonG = ExpGroup("GRH Stacks won").transform;
        s.Won = new LiveMesh(s.WonG, "multiplicity", Factory.SoftGlowIntensity, -6);
        s.WonTag = GsTag(s.WonG, "multiplicity won\n<size=80%>(claimed)</size>", w + new Vector3(0f, -1.3f - 2f * GsHalf(14f), -.1f), 14f, GrhGold);
        GsFit(s.WonTag, 14f, 11f);

        // the claim above the last link, centred on the picture
        s.ClaimG = ExpGroup("GRH Stacks claim").transform;
        float top = GsLinkLeft(o, GsDrawnLinks).y + .5f * GsBoxH;
        s.Claim = GsTag(s.ClaimG, "m ≈ √X lifts,\neach mimicking one order of multiplicity\n(" + Tint(GrhViolet, "the note's claim") + ")",
            new Vector3(o.x + GsChainX, top + 1.4f + 3.2f * GsHalf(14f), b.z - .1f), 14f, GsWhite);
        GsFit(s.Claim, 14f, 40f);

        // under the chain: U(1), one arrow turning; U(2), two turned together, trading length
        s.UG = ExpGroup("GRH Stacks u").transform;
        s.UMesh = new LiveMesh(s.UG, "arrows", Factory.GlowIntensity, -6);
        Vector3 u = o + new Vector3(GsChainX, GsUY, 0f);
        s.U1Tag = GsTag(s.UG, "U(1):  turning one arrow", u + new Vector3(-GsUDx, -GsUR - 1.2f - GsHalf(14f), -.1f), 14f, GsWhite);
        GsFit(s.U1Tag, 14f, 18f);
        s.U2Tag = GsTag(s.UG, "U(2):  two arrows turned together,\n|z<sub>1</sub>|<sup>2</sup> + |z<sub>2</sub>|<sup>2</sup> kept the same",
            u + new Vector3(0f, -GsUR - 1.2f - 2f * GsHalf(14f), -.1f), 14f, GsWhite);
        GsFit(s.U2Tag, 14f, 22f);
    }

    /// <summary>The 7-hour clock (P5) and Pascal's row 7 under it.</summary>
    void GsBuildClock(GsScene s, Vector3 o)
    {
        Vector3 c = o + new Vector3(GsClockX, GsClockY, 0f);
        s.ClockG = ExpGroup("GRH Stacks clock").transform;
        s.Clock = new LiveMesh(s.ClockG, "clock", Factory.GlowIntensity, -6);
        s.ClockTitle = GsTag(s.ClockG, "F<sub>7</sub>:  the field of 7 elements, a 7-hour clock", c + new Vector3(0f, GsClockR + 2.4f + GsHalf(15f), -.1f),
            15f, GsNote);
        GsFit(s.ClockTitle, 15f, 30f);
        for (int h = 0; h < 7; h++)
            s.Hours[h] = GsTag(s.ClockG, h.ToString(CultureInfo.InvariantCulture), c + GsHourDir(h) * (GsClockR + 1.5f) + Vector3.back * .1f, 18f, GsWhite);
        s.HopTag = GsTag(s.ClockG, "", c + new Vector3(0f, -GsClockR - 2.3f - GsHalf(15f), -.1f), 15f, GrhGold);
        s.Fermat = GsTag(s.ClockG, "c<sup>7</sup> = c  for every hour c", c + new Vector3(0f, -GsClockR - 2.3f - 3f * GsHalf(15f) - .5f, -.1f), 15f,
            GsWhite);
        GsFit(s.Fermat, 15f, 26f);

        // Pascal's row 7, one label per number so the middle ones can turn to 0 in place
        s.PascalG = ExpGroup("GRH Stacks pascal").transform;
        float y = GsClockY - GsClockR - 9.6f;
        for (int i = 0; i < 8; i++)
        {
            Vector3 at = o + new Vector3(GsClockX + (i - 3.5f) * GsPascalGap, y, -.1f);
            s.PascalA[i] = GsTag(s.PascalG, GsPascal7[i].ToString(CultureInfo.InvariantCulture), at, 16f, GsWhite);
            s.PascalB[i] = GsTag(s.PascalG, i == 0 || i == 7 ? "1" : "0", at, 16f, i == 0 || i == 7 ? GsWhite : GrhRed);
        }

        s.PascalTag = GsTag(s.PascalG, "Pascal's row 7:  every middle number is a multiple of 7", o + new Vector3(GsClockX, y + 1.2f + GsHalf(14f), -.1f),
            14f, GsNote);
        GsFit(s.PascalTag, 14f, 24f);
        s.Identity = GsTag(s.PascalG, "on the clock they vanish:  (a + b)<sup>7</sup> = a<sup>7</sup> + b<sup>7</sup>",
            o + new Vector3(GsClockX, y - 1.3f - GsHalf(15f), -.1f), 15f, GrhGold);
        GsFit(s.Identity, 15f, 24f);
    }

    /// <summary>Hour h of the 7-hour clock: at 90° − h·360°/7 from +x, clockwise from the top.</summary>
    static Vector3 GsHourDir(float h)
    {
        float a = (90f - h * 360f / 7f) * Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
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
        float demo = Tw("gs.demo", 0f), m = Tw("gs.m", 1f), droots = Tw("gs.droots", 0f), neckTag = Tw("gs.necktag", 0f);
        float chain = Tw("gs.chain", 0f), links = Tw("gs.links", 0f), won = Tw("gs.won", 0f);
        float claim = Tw("gs.claim", 0f), dict = Tw("gs.dict", 0f), u = Tw("gs.u", 0f), uturn = Tw("gs.uturn", 0f);
        float clock = Tw("gs.clock", 0f), hop = Tw("gs.hop", 1f), pascal = Tw("gs.pascal", 0f), hopTag = Tw("gs.hoptag", 1f);
        Tw("gs.twist", 0f); // kept for old scripts

        Vector3 o = GrhStackOrigin;
        GsZoom(s, o);
        int q = qv < 100f ? 49 : 169;
        if (q != s.Q) GsField(s, q, o);
        // each piece only while its group stands (exp:clearchild may take one away)
        if (s.NecklaceG != null)
        {
            GsNecklace(s, points);
            GsShow(s.NeckTag, Mathf.Clamp01(neckTag) * (1f - Mathf.Clamp01(bars)));
        }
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
        if (s.DemoG != null) GsDemo(s, o, demo, m, droots);
        if (s.ChainG != null) GsChain(s, o, chain, links);
        if (s.UG != null) GsU(s, o, u, uturn);
        if (s.ClockG != null && s.PascalG != null) GsClock(s, o, clock, hop, pascal, hopTag);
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
            s.RingStage = -1; // GsRings writes the text for the stage the rings are at
            GsFit(s.RingsTag, 14f, 36f);
            // above the top point's stack: clear of its rings in a flat view and in an oblique one
            s.RingsTag.Box.transform.position = s.Pts[0] + Vector3.back * (r * s.Hs) + new Vector3(0f, s.Rr + .7f + 1.2f * GsHalf(14f), 0f);
        }

        if (s.PoleTag?.Box != null)
        {
            s.PoleTag.Box.TextField.text = $"pole at ∞:  order ≤ {pole}\n<size=75%>(drawn short)</size>";
            GsFit(s.PoleTag, 15f, 22f);
        }

        if (s.NeckTag?.Box != null)
        {
            s.NeckTag.Box.TextField.text = $"the {GrhNum(s.N)} points of y² = x³ + 1 over F<sub>{q}</sub>, drawn round a circle;\n" +
                                          "P<sub>∞</sub> in the middle: the point at infinity";
            GsFit(s.NeckTag, 14f, 38f);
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
            GsFit(s.Result, 17f, 46f);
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
        // one ring: the function vanishes at every point; from 1.6 on, the power that stacks them
        int stage = h < 1.6f ? 0 : 1;
        if (stage != s.RingStage && s.RingsTag?.Box != null)
        {
            s.RingStage = stage;
            string rs = s.R.ToString(CultureInfo.InvariantCulture);
            s.RingsTag.Box.TextField.text = stage == 0 ? "a zero at every point:  one ring each"
                : $"a {rs}th power:  {rs} rings, a zero {rs} times over";
            GsFit(s.RingsTag, 14f, 36f);
        }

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

    void GsDemo(GsScene s, Vector3 o, float demo, float m, float droots)
    {
        float a = Mathf.Clamp01(demo), mm = Mathf.Clamp(m, 1f, 8f), ra = Mathf.Clamp01(droots);
        GsFade(s.DemoAxis, ref s.FadeAxis, a);
        GsFade(s.DemoCurve, ref s.FadeCurve, a);
        GsFade(s.DemoRings, ref s.FadeDemoRings, a * ra);
        Vector3 d = o + new Vector3(GsDemoX, 0f, 0f);
        long sig = GsMix(GsMix(GsSeed, GsKey(mm, 10000f)), GsKey(s.W));
        if (sig != s.SigDemo)
        {
            s.SigDemo = sig;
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

            // its roots: −1, 0, 1
            for (int r = -1; r <= 1; r++) GsDot(s.DemoCurve, d + new Vector3(r * GsDemoScale, 0f, -.1f), .55f, GrhGold);
            s.DemoCurve.End();

            // the rings, out of the page: one on −1 and on 1, m on 0 (the next one fading in with the fraction)
            float w = Mathf.Min(s.W * .8f, GsDemoRr * .16f);
            Vector3 u = Vector3.right * GsDemoRr, v = Vector3.up * GsDemoRr;
            s.DemoRings.Begin();
            for (int r = -1; r <= 1; r += 2) GsOval(s.DemoRings, d + new Vector3(r * GsDemoScale, 0f, 0f) + Vector3.back * GsDemoHs, u, v, GsCircle16, GrhGold, w);
            for (int j = 1; j <= Mathf.CeilToInt(mm); j++)
            {
                float ja = Mathf.Clamp01(mm - (j - 1));
                if (ja <= .002f) break;
                GsOval(s.DemoRings, d + Vector3.back * (j * GsDemoHs), u, v, GsCircle16, new Color(GrhGold.r, GrhGold.g, GrhGold.b, ja), w);
            }

            s.DemoRings.End();
        }

        // each label as m reaches it; the latest bright, the earlier ones dimmed
        float l2 = Mathf.Clamp01((mm - 1.5f) * 2f), l7 = Mathf.Clamp01((mm - 6.5f) * 2f);
        GsShow(s.MTags[0], a * (1f - .65f * l2));
        GsShow(s.MTags[1], a * l2 * (1f - .65f * l7));
        GsShow(s.MTags[2], a * l7);
        GsShow(s.Caption, a);
    }

    // ---- P3: the note's chain of theta lifts -----------------------------------------------------------------------------

    /// <summary>The middle of link j's left edge (j = 0 … 3; GsDrawnLinks for the last link, U(X_m)).</summary>
    static Vector3 GsLinkLeft(Vector3 o, int j)
    {
        float y = GsBaseY + GsLinkFirst + Mathf.Min(j, GsDrawnLinks - 1) * GsLinkPitch + (j >= GsDrawnLinks ? GsLinkTopGap : 0f);
        return o + new Vector3(GsChainX + GsBarLeft, y, 0f);
    }

    /// <summary>The prime sum the chain rises from: under the π column.</summary>
    static Vector3 GsBasePoint(Vector3 o) => o + new Vector3(GsChainX + GsBarLeft + .5f * GsBlockW, GsBaseY, 0f);

    /// <summary>
    /// The chain as built so far. Link j is built while gs.links runs from j to j + 1 (f = links − j): its θ arrow grows up
    /// from link j − 1 (f 0 … .3), the old blocks rise into it (.15 … .55), the new block μ_j[t] widens in (.5 … .8), and its
    /// outline and name come last (.75 … 1). Link 0 just fades in. From 4 on, "⋮" and then the last link U(X_m).
    /// </summary>
    void GsChain(GsScene s, Vector3 o, float chain, float links)
    {
        float a = Mathf.Clamp01(chain), n = Mathf.Clamp(links, 0f, GsMaxLinks);
        GsFade(s.Chain, ref s.FadeChain, a);
        long sig = GsMix(GsMix(GsSeed, GsKey(n, 10000f)), GsKey(s.W));
        if (sig != s.SigChain)
        {
            s.SigChain = sig;
            s.Chain.Begin();
            // the base: the prime sum the chain is for (the note ties only the chain's length to it), a gold dot
            GsDot(s.Chain, GsBasePoint(o) + Vector3.back * .05f, .5f, GrhGold);
            for (int j = 0; j < GsDrawnLinks; j++)
            {
                float f = Mathf.Clamp01(n - j);
                if (f <= .002f) break;
                Vector3 left = GsLinkLeft(o, j);
                if (j == 0)
                {
                    float e = Mathf.Clamp01(f / .6f);
                    GsBlock(s.Chain, left, 0, GrhGold, e, 1f, s.W);
                    GsOutline(s.Chain, left, GsBlockW, GsLinkCol, Mathf.Clamp01((f - .4f) / .6f), s.W);
                    continue;
                }

                Vector3 below = GsLinkLeft(o, j - 1);
                // the lift: θ's arrow up the π column
                float ga = Mathf.Clamp01(f / .3f);
                Vector3 a0 = below + new Vector3(.5f * GsBlockW, .5f * GsBoxH + .15f, 0f), a1 = left + new Vector3(.5f * GsBlockW, -.5f * GsBoxH - .15f, 0f);
                GsArrow(s.Chain, a0, Vector3.Lerp(a0, a1, ga), GsLinkCol, Mathf.Clamp01(ga * 3f), s.W);
                // the old blocks rise from the link below
                float rise = Mathf.Clamp01((f - .15f) / .4f), re = rise * rise * (3f - 2f * rise);
                Vector3 at = Vector3.Lerp(below, left, re);
                for (int k = 0; k < j; k++) GsBlock(s.Chain, at, k, k == 0 ? GrhGold : GsBlockCol(k), Mathf.Clamp01(rise * 2f), 1f, s.W);
                // the new block widens in on the right
                float nb = Mathf.Clamp01((f - .5f) / .3f);
                if (nb > .002f) GsBlock(s.Chain, left, j, GsBlockCol(j), nb, nb, s.W);
                GsOutline(s.Chain, left, (j + 1) * GsBlockW, GsLinkCol, Mathf.Clamp01((f - .75f) / .25f), s.W);
            }

            // ⋮, then the last link: π, μ₁, μ₂, a gap with three dots, μ_m
            float dots = Mathf.Clamp01((n - GsDrawnLinks) * 2f), topA = Mathf.Clamp01(n - GsDrawnLinks - .5f);
            Vector3 l3 = GsLinkLeft(o, GsDrawnLinks - 1), lt = GsLinkLeft(o, GsDrawnLinks);
            if (dots > .002f)
            {
                float x = l3.x + .5f * GsBlockW;
                for (int i = -1; i <= 1; i++)
                    GsDot(s.Chain, new Vector3(x, .5f * (l3.y + lt.y) + i * .9f, l3.z - .1f), .2f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, dots));
            }

            if (topA > .002f)
            {
                for (int k = 0; k < 3; k++) GsBlock(s.Chain, lt, k, k == 0 ? GrhGold : GsBlockCol(k), topA, 1f, s.W);
                Vector3 last = lt + new Vector3(3f * GsBlockW + GsTopGapW, 0f, 0f);
                GsBlock(s.Chain, last, 0, GsBlockCol(5), topA, 1f, s.W);
                for (int i = -1; i <= 1; i++)
                    GsDot(s.Chain, lt + new Vector3(3f * GsBlockW + .5f * GsTopGapW + i * .5f, 0f, -.1f), .12f,
                        new Color(GsWhite.r, GsWhite.g, GsWhite.b, topA));
                GsOutline(s.Chain, lt, GsTopW, GsLinkCol, topA, s.W);
            }

            s.Chain.End();
        }

        for (int j = 0; j < GsDrawnLinks; j++) GsShow(s.LinkTags[j], a * Mathf.Clamp01((n - j - .75f) / .25f));
        GsShow(s.BlockTags[0], a * Mathf.Clamp01((n - .4f) / .6f));
        for (int j = 1; j < GsDrawnLinks; j++) GsShow(s.BlockTags[j], a * Mathf.Clamp01((n - j - .6f) / .25f));
        float topTag = Mathf.Clamp01(n - GsDrawnLinks - .5f);
        GsShow(s.BlockTags[GsDrawnLinks], a * topTag);
        for (int j = 1; j < GsDrawnLinks; j++) GsShow(s.ThetaTags[j - 1], a * Mathf.Clamp01((n - j) / .3f));
        // π in each later link once its old blocks have risen into it (link j: gs.links past j + .55)
        for (int j = 1; j < GsDrawnLinks; j++) GsShow(s.PiTags[j - 1], a * Mathf.Clamp01((n - j - .45f) / .15f));
        GsShow(s.PiTags[GsDrawnLinks - 1], a * Mathf.Clamp01(n - GsDrawnLinks - .5f));
        GsShow(s.ThetaTags[GsDrawnLinks - 1], a * Mathf.Clamp01((n - GsDrawnLinks) * 2f));
        GsShow(s.LastLink, a * topTag);
        GsShow(s.BaseTag, a);
    }

    /// <summary>The colour of block k of a link (π is gold): violets, a little lighter and darker in turn.</summary>
    static Color GsBlockCol(int k) => k % 2 == 1 ? GrhViolet : Color.Lerp(GrhViolet, Color.white, .3f);

    /// <summary>Block k of the bar whose left edge's middle is <paramref name="left"/>: a soft fill and a thin rim, alpha a,
    /// widened from its left edge by <paramref name="grow"/>.</summary>
    static void GsBlock(LiveMesh m, Vector3 left, int k, Color col, float a, float grow, float w)
    {
        if (a <= .002f || grow <= .002f) return;
        float x0 = k * GsBlockW + .12f, x1 = x0 + (GsBlockW - .24f) * grow, h = .5f * GsBoxH - .12f;
        Vector3 p0 = left + new Vector3(x0, -h, -.02f), p1 = left + new Vector3(x1, -h, -.02f), p2 = left + new Vector3(x1, h, -.02f),
            p3 = left + new Vector3(x0, h, -.02f);
        m.Quad(p0, p1, p2, p3, new Color(col.r, col.g, col.b, .3f * a));
        Color rim = new(col.r, col.g, col.b, .95f * a);
        m.Seg(p0, p1, rim, w * .9f);
        m.Seg(p1, p2, rim, w * .9f);
        m.Seg(p2, p3, rim, w * .9f);
        m.Seg(p3, p0, rim, w * .9f);
    }

    /// <summary>A link's outline round its blocks, <paramref name="width"/> wide.</summary>
    static void GsOutline(LiveMesh m, Vector3 left, float width, Color col, float a, float w)
    {
        if (a <= .002f) return;
        float h = .5f * GsBoxH + .12f;
        Color c = new(col.r, col.g, col.b, a);
        Vector3 p0 = left + new Vector3(-.12f, -h, -.03f), p1 = left + new Vector3(width + .12f, -h, -.03f), p2 = left + new Vector3(width + .12f, h, -.03f),
            p3 = left + new Vector3(-.12f, h, -.03f);
        m.Seg(p0, p1, c, w * 1.3f);
        m.Seg(p1, p2, c, w * 1.3f);
        m.Seg(p2, p3, c, w * 1.3f);
        m.Seg(p3, p0, c, w * 1.3f);
    }

    /// <summary>An arrow from a to b with a small head.</summary>
    static void GsArrow(LiveMesh m, Vector3 a, Vector3 b, Color col, float alpha, float w)
    {
        Vector3 d = b - a;
        float len = d.magnitude;
        if (alpha <= .002f || len < .05f) return;
        Color c = new(col.r, col.g, col.b, alpha);
        d /= len;
        Vector3 side = Vector3.Cross(d, Vector3.forward).normalized;
        float head = Mathf.Min(.55f, len * .45f);
        m.Seg(a, b, c, w * 1.4f);
        m.Seg(b, b - d * head + side * head * .6f, c, w * 1.4f);
        m.Seg(b, b - d * head - side * head * .6f, c, w * 1.4f);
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
            // one ring per lift: ring j comes as link j's new block lands (gs.links = j + .8 … j + 1), so m lifts make m
            // rings; while it comes, a thin leader runs to it from the new block
            int count = Mathf.CeilToInt(n);
            for (int j = 1; j < count; j++)
            {
                float f = n - j, ra = Mathf.Clamp01((f - .8f) / .2f);
                if (ra <= .002f) break;
                Vector3 ringC = c + Vector3.back * (j * GsWonHs);
                GsOval(s.Won, ringC, Vector3.right * GsWonR, Vector3.up * GsWonR, GsCircle16, new Color(GrhGold.r, GrhGold.g, GrhGold.b, ra), w);
                float lead = Mathf.Clamp01((f - .75f) / .15f) * Mathf.Clamp01((1.6f - f) / .4f);
                if (lead > .002f && j < GsDrawnLinks)
                {
                    Vector3 from = GsLinkLeft(o, j) + new Vector3(j * GsBlockW + .2f, -.5f * GsBoxH, -.05f);
                    s.Won.Seg(from, ringC + Vector3.right * GsWonR, new Color(GsLinkCol.r, GsLinkCol.g, GsLinkCol.b, .7f * lead), w * 1.2f);
                }
            }

            s.Won.End();
        }

        GsShow(s.WonTag, a);
    }

    // ---- P3's foot: U(1) and U(2) -----------------------------------------------------------------------------------------

    /// <summary>U(1): one arrow on a circle, turned by gs.uturn; U(2) (gs.u 1 … 2): a second circle and arrow, the two
    /// lengths cos φ and sin φ trading as they turn (|z₁|² + |z₂|² = 1 throughout).</summary>
    void GsU(GsScene s, Vector3 o, float u, float turn)
    {
        float a1 = Mathf.Clamp01(u), a2 = Mathf.Clamp01(u - 1f);
        long sig = GsMix(GsMix(GsMix(GsSeed, GsKey(u)), GsKey(turn, 1000f)), GsKey(s.W));
        if (sig != s.SigU)
        {
            s.SigU = sig;
            s.UMesh.Begin();
            Vector3 c = o + new Vector3(GsChainX, GsUY, 0f), c1 = c + new Vector3(-GsUDx, 0f, 0f), c2 = c + new Vector3(GsUDx, 0f, 0f);
            // with U(2) on, the lengths trade: φ swings about 45°
            float phi = Mathf.Lerp(0f, Mathf.PI * .25f * (1f + .5f * Mathf.Sin(turn * .8f)), a2);
            float r1 = Mathf.Cos(phi), r2 = Mathf.Sin(phi);
            if (a1 > .002f)
            {
                GsOval(s.UMesh, c1, Vector3.right * GsUR, Vector3.up * GsUR, GsCircle32, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * a1), s.W);
                GsArrow(s.UMesh, c1, c1 + new Vector3(Mathf.Cos(turn), Mathf.Sin(turn), 0f) * (GsUR * r1), GrhGold, a1, s.W * 1.2f);
                GsDot(s.UMesh, c1, .18f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, a1));
            }

            if (a2 > .002f)
            {
                GsOval(s.UMesh, c2, Vector3.right * GsUR, Vector3.up * GsUR, GsCircle32, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * a2), s.W);
                float t2 = 1.7f * turn + 1f;
                GsArrow(s.UMesh, c2, c2 + new Vector3(Mathf.Cos(t2), Mathf.Sin(t2), 0f) * (GsUR * r2), GrhViolet, a2, s.W * 1.2f);
                GsDot(s.UMesh, c2, .18f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, a2));
            }

            s.UMesh.End();
        }

        GsShow(s.U1Tag, a1 * Mathf.Clamp01(1f - a2 * 2f));
        GsShow(s.U2Tag, Mathf.Clamp01(a2 * 2f - 1f));
    }

    // ---- P5: the 7-hour clock and Pascal's row 7 ---------------------------------------------------------------------------

    void GsClock(GsScene s, Vector3 o, float clock, float hop, float pascal, float hopTag)
    {
        float a = Mathf.Clamp01(clock), hp = Mathf.Clamp(hop, 1f, 7f);
        long sig = GsMix(GsMix(GsMix(GsSeed, GsKey(a)), GsKey(hp, 1000f)), GsKey(s.W));
        if (sig != s.SigClock)
        {
            s.SigClock = sig;
            Vector3 c = o + new Vector3(GsClockX, GsClockY, 0f);
            s.Clock.Begin();
            if (a > .002f)
            {
                GsOval(s.Clock, c, Vector3.right * GsClockR, Vector3.up * GsClockR, GsCircle32, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .9f * a), s.W);
                for (int h = 0; h < 7; h++) GsDot(s.Clock, c + GsHourDir(h) * GsClockR, .45f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, a));
                // the hops so far, as chords: 3 → 2 → 6 → 4 → 5 → 1 → 3
                int k = Mathf.FloorToInt(hp);
                float f = hp - k;
                for (int i = 1; i < k; i++)
                    s.Clock.Seg(c + GsHourDir(GsHops[i]) * GsClockR, c + GsHourDir(GsHops[i + 1]) * GsClockR, new Color(GrhGold.r, GrhGold.g, GrhGold.b, .45f * a), s.W);
                Vector3 from = c + GsHourDir(GsHops[k]) * GsClockR, to = k < 7 ? c + GsHourDir(GsHops[k + 1]) * GsClockR : from;
                if (k < 7 && f > .002f) s.Clock.Seg(from, Vector3.Lerp(from, to, f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .45f * a), s.W);
                // the hand: from the centre to where the hop has got to (it runs along the chord)
                Vector3 tip = Vector3.Lerp(from, to, f);
                Vector3 dir = (tip - c).normalized;
                GsArrow(s.Clock, c, c + dir * ((tip - c).magnitude - .7f), GrhGold, a, s.W * 1.3f);
                GsDot(s.Clock, tip, .62f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, a));
                GsDot(s.Clock, c, .25f, new Color(GsWhite.r, GsWhite.g, GsWhite.b, a));
            }

            s.Clock.End();
        }

        // "3^k = … → hour h" for the hop the hand is on (it changes half-way through a hop); "c⁷ = c" once back at 3
        int shown = Mathf.Clamp(Mathf.FloorToInt(hp + .5f), 1, 7);
        if (shown != s.HopShown && s.HopTag?.Box != null)
        {
            s.HopShown = shown;
            string v = GsHopVal[shown], tail = shown == 7 ? ":  back to 3" : "";
            s.HopTag.Box.TextField.text = shown == 1 ? "3<sup>1</sup> = 3  →  hour 3"
                : $"3<sup>{shown}</sup> = {v}  →  hour {GsHops[shown]}{tail}";
            GsFit(s.HopTag, 15f, 26f);
        }

        float p = Mathf.Max(0f, pascal);
        GsShow(s.ClockTitle, a);
        for (int h = 0; h < 7; h++) GsShow(s.Hours[h], a);
        // the hop's readout and c⁷ = c give way to Pascal's row, which takes their place under the clock
        float row = Mathf.Clamp01(p * 2f);
        float keep = Mathf.Clamp01(hopTag) * (1f - row);
        GsShow(s.HopTag, a * Mathf.Clamp01((hop - .6f) * 3f) * keep);
        GsShow(s.Fermat, a * Mathf.Clamp01((hp - 6.6f) / .4f) * keep);
        // Pascal's row, then its middle numbers turning to 0, then the identity
        float rowA = Mathf.Clamp01(p * 2f), turn = Mathf.Clamp01((p - 1f) / .6f);
        for (int i = 0; i < 8; i++)
        {
            bool edge = i == 0 || i == 7;
            GsShow(s.PascalA[i], rowA * (edge ? 1f : 1f - turn));
            GsShow(s.PascalB[i], edge ? 0f : rowA * turn);
        }

        GsShow(s.PascalTag, rowA);
        GsShow(s.Identity, Mathf.Clamp01((p - 1.5f) / .5f));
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
        Vector3 LinkTop(int j)
        {
            j = Mathf.Clamp(j, 0, GsDrawnLinks);
            float width = j < GsDrawnLinks ? (j + 1) * GsBlockW : GsTopW;
            return GsLinkLeft(o, j) + new Vector3(.5f * width, .5f * GsBoxH + .15f, 0f) + lift;
        }

        Vector3 Block(int j)
        {
            j = Mathf.Clamp(j, 0, GsDrawnLinks);
            return j < GsDrawnLinks ? GsLinkLeft(o, j) + new Vector3((j + .5f) * GsBlockW, 0f, 0f) + lift
                : GsLinkLeft(o, GsDrawnLinks) + new Vector3(GsTopW - .5f * GsBlockW, 0f, 0f) + lift;
        }

        Vector3 clockC = o + new Vector3(GsClockX, GsClockY, 0f);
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
            case "rootl": return o + new Vector3(GsDemoX - GsDemoScale, 0f, 0f) + Vector3.back * GsDemoHs + lift;
            case "rootr": return o + new Vector3(GsDemoX + GsDemoScale, 0f, 0f) + Vector3.back * GsDemoHs + lift;
            case "rootstack": return o + new Vector3(GsDemoX, 0f, 0f) + Vector3.back * (Mathf.Clamp(Tw("gs.m", 1f), 1f, 8f) * GsDemoHs) + lift;
            case "chain/link":
            case "link": return LinkTop(idx < 0 ? 0 : idx);
            case "chain/block":
            case "block": return Block(idx < 0 ? 1 : idx);
            case "chain/base":
            case "base": return GsBasePoint(o) + lift;
            case "chain/top": return LinkTop(n > GsDrawnLinks + .5f ? GsDrawnLinks : Mathf.Max(0, Mathf.CeilToInt(n) - 1));
            case "chain/won":
            case "won": return b + new Vector3(GsWonDx, 0f, 0f) + Vector3.back * (Mathf.Clamp(Mathf.Ceil(n) - 1f, 0f, GsMaxLinks - 1) * GsWonHs) + lift;
            case "chain":
                return GsLinkLeft(o, 2) + new Vector3(1.5f * GsBlockW, 0f, 0f) + lift;
            case "u1": return o + new Vector3(GsChainX - GsUDx, GsUY, 0f) + lift;
            case "u2": return o + new Vector3(GsChainX + GsUDx, GsUY, 0f) + lift;
            case "u": return o + new Vector3(GsChainX, GsUY, 0f) + lift;
            case "clock": return clockC + lift;
            case "hour": return clockC + GsHourDir(Mathf.Clamp(idx, 0, 6)) * GsClockR + lift;
            case "hand":
            {
                float hp = Mathf.Clamp(Tw("gs.hop", 1f), 1f, 7f);
                int hk = Mathf.FloorToInt(hp);
                Vector3 h0 = GsHourDir(GsHops[hk]) * GsClockR, h1 = hk < 7 ? GsHourDir(GsHops[hk + 1]) * GsClockR : h0;
                return clockC + Vector3.Lerp(h0, h1, hp - hk) + lift;
            }
            case "pascal": return o + new Vector3(GsClockX + (idx < 0 ? 0f : (Mathf.Clamp(idx, 0, 7) - 3.5f) * GsPascalGap), GsClockY - GsClockR - 9.6f, 0f) + lift;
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
