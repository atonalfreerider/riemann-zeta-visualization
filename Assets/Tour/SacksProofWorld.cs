using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// Visual worlds for the consolidated proof of the Riemann Hypothesis and Dirichlet GRH (rhp1 … rhp6), set up by
/// exp:grh:proof. Five panels spaced 120 units apart along +x from O = GrhProofOrigin = (55500, 800, 0):
///
///   P0, at O + (0, 0)     The One-Sided Trap (§2):
///                         upper strip: zeros of L(s, ψ) (gold) vs quadratic twist L(s, ψχ_K) (cyan), with a large-sieve
///                         clear box [β, 1] × [−T, T] keeping twist zeros away from a rogue zero at β (pr.sep, pr.twist, pr.rogue);
///                         lower chart: R_{q₀}(y) under the one-sided Landau ceiling y^(β − 1), crushing a rogue wave (pr.landau, pr.ceil, pr.roguewave).
///   P1, at O + (120, 0)   The Behrend Sphere & Sparse Places Φ_b (§3.2):
///                         rotating 3D wireframe sphere of lattice points where no straight line hits 3 points (pr.sphere, pr.pts, pr.chord, pr.rot);
///                         lower ring/strip of cyclotomic places Φ = (ℤ/q₁ℤ)^× highlighting the sparse gold subset Φ_b (pr.places).
///   P2, at O + (240, 0)   Wolsey Greedy Coverage (Theorem B) & Twisted-Lattice Product Formula (Theorem 3.4):
///                         upper mosaic: 120 tiles of target space V_Y greedily tiled by translates s ∈ 𝔊, shrinking the uncovered red
///                         sliver exponentially to ≤ 4/b² (pr.cover, pr.steps 0 … 8);
///                         lower ledger: Archimedean covolume + ℓ-adic index + twisted volume ≥ 0 (pr.prod).
///   P3, at O + (360, 0)   The Iterated Seesaw, Comparison Filter & The Great Cancellation (§4, §5, §7):
///                         upper diagram: parallel chains X₀ → … → X_m and Y₀ → … → Y_m linked by the seesaw bridge, plus U_ϑ
///                         filtering out red false lifts (pr.seesaw, pr.filter);
///                         lower balance: Theorem C floor d_T(M − 3L) vs Theorems A+B ceiling d_T(M + L) − n·m·rem + 2d_T I₀;
///                         the two giant d_T M towers flash and cancel identically, leaving m·rem ≤ f a log⁵ b ⇒ R_{q₀}(y) ≤ y^(−½ + ε) (pr.cancel 0 … 4).
///   P4, at O + (480, 0)   Independent Lean 4 Verification Ledger (README §4):
///                         6 crisp rows revealing the dual kernel replays (con-leche + from-source lake build & leanchecker),
///                         strictly 3 standard axioms, and transparent human-review status (pr.verify 0 … 6).
///
/// Callouts: exp:callgrh:proof/PART (GrhProofPoint).
/// </summary>
public partial class SacksSpiral
{
    const string PrGroup = "GRH Proof";

    class PrScene
    {
        public Transform Root;
        public LiveMesh Fill, Lines, Accent;
        // P0 labels
        public TextBox P0Title, P0StripLabel, P0BoxLabel, P0RogueLabel, P0ChartTitle, P0CeilLabel, P0WaveLabel;
        // P1 labels
        public TextBox P1Title, P1ChordLabel, P1PlacesTitle, P1WeightLabel;
        // P2 labels
        public TextBox P2Title, P2CoverStat, P2ProdTitle, P2ProdEq, P2ProdSub;
        public readonly TextBox[] P2BlockTags = new TextBox[4];
        // P3 labels
        public TextBox P3Title, P3SeesawX, P3SeesawY, P3FilterLabel, P3FloorTag, P3CeilTag, P3CancelBanner, P3ResultEq, P3ResultSub;
        // P4 labels (ledger)
        public TextBox P4Title;
        public readonly TextBox[] P4Left = new TextBox[6], P4Right = new TextBox[6];
        // Precomputed Behrend sphere points and greedy-coverage tile order
        public Vector3[] SpherePts;
        public Vector2[] TilePos;
        public int[] TileStep;
        public string Sig = "";
    }

    PrScene prScene;

    static readonly string[,] PrVerifyRows =
    {
        { "Original (20 Nov 2026)", "Alpöge & Claude · 175,187 files · 1.47M decls" },
        { "Replay A (con-leche)", "14m 15s · 44.6 GiB RAM · exit 0 (--verified)" },
        { "Refactor (grh-lean)", "803 files · 299,902 LOC · readable structure" },
        { "Replay B (from source)", "lake build 27m 31s · leanchecker Main exit 0" },
        { "Axioms (PrintAxioms)", "propext, Classical.choice, Quot.sound · 0 sorry" },
        { "Current status", "Lean kernel verified · human peer review ongoing" },
    };

    void GrhProofInit()
    {
        ClearTweens("pr.");
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (!g.name.StartsWith(PrGroup, StringComparison.Ordinal)) continue;
            foreach (MeshFilter mf in g.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null && mf.GetComponent<TMP_Text>() == null) Destroy(mf.sharedMesh);
            Destroy(g.gameObject);
        }

        Vector3 o = GrhProofOrigin;
        PrScene s = new() { Root = ExpGroup(PrGroup).transform };
        prScene = s;
        s.Fill = new LiveMesh(s.Root, "proof fill", Factory.SoftGlowIntensity, -9);
        s.Lines = new LiveMesh(s.Root, "proof lines", Factory.GlowIntensity, -7);
        s.Accent = new LiveMesh(s.Root, "proof accent", AttentionIntensity, -5);

        TextBox L(string text, Vector3 pos, float size, Color col, TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            TextBox tb = ExpLabelWide(s.Root, text, pos, size, col, align);
            Outline(tb.TextField);
            tb.TextField.alpha = 0f;
            return tb;
        }

        // ---- P0: O + (0, 0) ----
        Vector3 p0 = o;
        s.P0Title = L("quadratic-twist separation  (Lemma 2.2)", p0 + new Vector3(0f, 27.5f, -.2f), 20f, Color.white);
        s.P0StripLabel = L("gold: L(s, ψ)   ·   cyan: twist L(s, ψχ<sub>K</sub>)", p0 + new Vector3(0f, 24f, -.2f), 14f, GrhCyan);
        s.P0BoxLabel = L("pick d by large sieve:\nno cyan zeros in [β, 1]", p0 + new Vector3(4.8f, 18.2f, -.2f), 12f, GrhGreen);
        s.P0RogueLabel = L("rogue zero ρ\ncan't hide", p0 + new Vector3(7.2f, 9.2f, -.2f), 13f, GrhRed);
        s.P0ChartTitle = L("Landau's one-sided ceiling  (Theorem 2.3)", p0 + new Vector3(0f, -1.8f, -.2f), 18f, Color.white);
        s.P0CeilLabel = L("ceiling:  R<sub>q<sub>0</sub></sub>(y) ≤ y<sup><size=140%>β − 1</size></sup>", p0 + new Vector3(7.5f, -6.5f, -.2f), 14.5f, GrhGold);
        s.P0WaveLabel = L("rogue zero breaks ceiling → impossible", p0 + new Vector3(0f, -24.5f, -.2f), 14.5f, GrhRed);

        // ---- P1: O + (120, 0) ----
        Vector3 p1 = o + new Vector3(120f, 0f, 0f);
        s.P1Title = L("the Behrend sphere  (Theorem 3.1)", p1 + new Vector3(0f, 26f, -.2f), 20f, Color.white);
        s.P1ChordLabel = L("a line meets a sphere at most twice:\nno 3 points in arithmetic progression", p1 + new Vector3(0f, -6.8f, -.2f), 14.5f, GrhGold);
        s.P1PlacesTitle = L("cyclotomic places Φ = (Z/q<sub>1</sub>Z)<sup>×</sup>   →   sparse gold Φ<sub>b</sub>", p1 + new Vector3(0f, -12.8f, -.2f), 14.5f, GrhCyan);
        s.P1WeightLabel = L("weight κ(τ):  tall b on Φ<sub>b</sub>,  tiny a/x<sub>1</sub> elsewhere", p1 + new Vector3(0f, -24.5f, -.2f), 14f, Color.white);

        // ---- P2: O + (240, 0) ----
        Vector3 p2 = o + new Vector3(240f, 0f, 0f);
        s.P2Title = L("Theorem B:  greedy covering of target space V<sub>Y</sub>", p2 + new Vector3(0f, 26.5f, -.2f), 18.5f, Color.white);
        s.P2CoverStat = L("", p2 + new Vector3(0f, -1.6f, -.2f), 16f, GrhGold);
        s.P2ProdTitle = L("Twisted-Lattice Product Formula  (Theorem 3.4)", p2 + new Vector3(0f, -6.8f, -.2f), 17f, Color.white);
        s.P2ProdEq = L("0  ≤  cov(y)  +  2·ind(y)  +  n′(b<sub>short</sub> + b<sub>denom</sub>)  +  b<sub>vol</sub>", p2 + new Vector3(0f, -12.2f, -.2f), 14.5f, GrhCyan);
        s.P2ProdSub = L("from the product formula  log|q| + Σ<sub>p</sub> log|q|<sub>p</sub> = 0", p2 + new Vector3(0f, -24f, -.2f), 14f, GrhAxis);
        s.P2BlockTags[0] = L("cov(y)", p2 + new Vector3(-14.5f, -18.5f, -.2f), 13f, GrhGold);
        s.P2BlockTags[1] = L("2·ind(y)", p2 + new Vector3(-2.85f, -18.5f, -.2f), 12.5f, GrhCyan);
        s.P2BlockTags[2] = L("sliver", p2 + new Vector3(6.4f, -18.5f, -.2f), 12.5f, GrhViolet);
        s.P2BlockTags[3] = L("b<sub>vol</sub>", p2 + new Vector3(16.15f, -18.5f, -.2f), 13f, GrhGreen);

        // ---- P3: O + (360, 0) ----
        Vector3 p3 = o + new Vector3(360f, 0f, 0f);
        s.P3Title = L("seesaw chains & the great cancellation", p3 + new Vector3(0f, 27.5f, -.2f), 19f, Color.white);
        s.P3SeesawX = L("source chain (definite):  X<sub>0</sub> → X<sub>1</sub> → … → X<sub>m</sub>", p3 + new Vector3(0f, 23.2f, -.2f), 14f, GrhGold);
        s.P3SeesawY = L("target chain (indefinite):  Y<sub>0</sub> → Y<sub>1</sub> → … → Y<sub>m</sub>", p3 + new Vector3(0f, 10.2f, -.2f), 14f, GrhCyan);
        s.P3FilterLabel = L("comparison U<sub>θ</sub>:  kills red false lifts, keeps true image", p3 + new Vector3(0f, 5.4f, -.2f), 13.5f, GrhViolet);
        s.P3FloorTag = L("Theorem C\n(floor)\nd<sub>T</sub>(M − 3L)", p3 + new Vector3(-11f, -23.5f, -.2f), 14f, GrhCyan);
        s.P3CeilTag = L("Theorems A + B\n(ceiling)\nd<sub>T</sub>(M + L) − n·m·rem", p3 + new Vector3(11f, -23.5f, -.2f), 14f, GrhGold);
        s.P3CancelBanner = L("d<sub>T</sub> · M   CANCELS IDENTICALLY", p3 + new Vector3(0f, -12.0f, -.4f), 20f, Color.white);
        s.P3ResultEq = L("m · rem  ≤  f · a · log<sup><size=140%>5</size></sup> b", p3 + new Vector3(0f, -10.5f, -.4f), 21f, GrhGold);
        s.P3ResultSub = L("with m ≈ √x   →   R<sub>q<sub>0</sub></sub>(y)  ≤  y<sup><size=140%>−½ + ε</size></sup>   →   GRH", p3 + new Vector3(0f, -16.5f, -.4f), 15.5f, GrhGreen);

        // ---- P4: O + (480, 0) ----
        Vector3 p4 = o + new Vector3(480f, 0f, 0f);
        s.P4Title = L("independent Lean 4 verification ledger", p4 + new Vector3(0f, 24.5f, -.2f), 20f, Color.white);
        for (int r = 0; r < 6; r++)
        {
            float y = 17.5f - r * 7.5f;
            Color lc = r == 5 ? GrhGold : GrhCyan;
            Color rc = r == 5 ? Color.white : new Color(.92f, .94f, 1f);
            s.P4Left[r] = L(PrVerifyRows[r, 0], p4 + new Vector3(-24f, y, -.2f), 15.5f, lc, TextAlignmentOptions.Left);
            s.P4Right[r] = L(PrVerifyRows[r, 1], p4 + new Vector3(-24f, y - 3.0f, -.2f), 14.5f, rc, TextAlignmentOptions.Left);
        }

        // Precompute integer-sphere lattice points on x^2 + y^2 + z^2 = 21 (48 points) & x^2+y^2+z^2=14 (48 points)
        List<Vector3> sp = new();
        for (int ix = -4; ix <= 4; ix++)
            for (int iy = -4; iy <= 4; iy++)
                for (int iz = -4; iz <= 4; iz++)
                    if (ix * ix + iy * iy + iz * iz == 21)
                        sp.Add(new Vector3(ix, iy, iz).normalized);
        s.SpherePts = sp.ToArray();

        // Precompute 120 circular-mosaic tiles for Theorem B greedy coverage (each assigned to greedy step 1..8, leaving 2 red tiles for 4/b^2)
        int nTiles = 120;
        s.TilePos = new Vector2[nTiles];
        s.TileStep = new int[nTiles];
        float golden = Mathf.PI * (3f - Mathf.Sqrt(5f));
        for (int i = 0; i < nTiles; i++)
        {
            float r = Mathf.Sqrt((i + .5f) / nTiles) * 10.5f;
            float a = i * golden;
            s.TilePos[i] = new Vector2(r * Mathf.Cos(a), r * Mathf.Sin(a));
        }
        // Assign greedy steps deterministically: each step covers ~42% of remaining uncovered tiles
        bool[] cov = new bool[nTiles];
        int rem = nTiles;
        System.Random rng = new(20261128);
        for (int step = 1; step <= 8; step++)
        {
            int want = Mathf.Max(1, Mathf.RoundToInt(rem * 0.42f));
            if (rem - want < 2) want = Mathf.Max(0, rem - 2);
            List<int> avail = new();
            for (int i = 0; i < nTiles; i++) if (!cov[i]) avail.Add(i);
            // cluster spatially by angle for visual clarity
            float targetAng = step * 2.15f;
            avail.Sort((u, v) =>
            {
                float au = Mathf.Atan2(s.TilePos[u].y, s.TilePos[u].x) - targetAng + (float)(rng.NextDouble() * .6);
                float av = Mathf.Atan2(s.TilePos[v].y, s.TilePos[v].x) - targetAng + (float)(rng.NextDouble() * .6);
                return Mathf.Abs(Mathf.DeltaAngle(au * Mathf.Rad2Deg, 0f)).CompareTo(Mathf.Abs(Mathf.DeltaAngle(av * Mathf.Rad2Deg, 0f)));
            });
            for (int k = 0; k < want && k < avail.Count; k++)
            {
                cov[avail[k]] = true;
                s.TileStep[avail[k]] = step;
                rem--;
            }
        }

        StartCoroutine(GrhProofLoop(s));
    }

    IEnumerator GrhProofLoop(PrScene s)
    {
        while (s == prScene && s.Root != null)
        {
            float sep = Mathf.Clamp01(Tw("pr.sep", 0f)), twist = Mathf.Clamp01(Tw("pr.twist", 0f)), rogue = Mathf.Clamp01(Tw("pr.rogue", 0f));
            float landau = Mathf.Clamp01(Tw("pr.landau", 0f)), ceil = Mathf.Clamp01(Tw("pr.ceil", 0f)), rwave = Mathf.Clamp01(Tw("pr.roguewave", 0f));
            float sphere = Mathf.Clamp01(Tw("pr.sphere", 0f)), pts = Mathf.Clamp01(Tw("pr.pts", 0f)), chord = Mathf.Clamp01(Tw("pr.chord", 0f));
            float places = Mathf.Clamp01(Tw("pr.places", 0f)), rot = Tw("pr.rot", 0f);
            float cover = Mathf.Clamp01(Tw("pr.cover", 0f)), steps = Mathf.Clamp(Tw("pr.steps", 0f), 0f, 8f), prod = Mathf.Clamp01(Tw("pr.prod", 0f));
            float seesaw = Mathf.Clamp01(Tw("pr.seesaw", 0f)), filter = Mathf.Clamp01(Tw("pr.filter", 0f)), cancel = Mathf.Clamp(Tw("pr.cancel", 0f), 0f, 4f);
            float verify = Mathf.Clamp(Tw("pr.verify", 0f), 0f, 6f);

            Camera cam = Camera.main;
            float dist = cam != null ? Mathf.Min(120f, Vector3.Distance(cam.transform.position, GrhProofOrigin + new Vector3(Mathf.Clamp(cam.transform.position.x - GrhProofOrigin.x, 0f, 480f), 0f, 0f))) : 80f;
            float w = Mathf.Clamp(dist * .0022f, .05f, 1.0f);
            string sig = $"{sep:F2}|{twist:F2}|{rogue:F2}|{landau:F2}|{ceil:F2}|{rwave:F2}|{sphere:F2}|{pts:F2}|{chord:F2}|{places:F2}|{rot:F2}|{cover:F2}|{steps:F2}|{prod:F2}|{seesaw:F2}|{filter:F2}|{cancel:F2}|{verify:F2}|{w:F3}";
            if (sig != s.Sig)
            {
                s.Sig = sig;
                PrDraw(s, sep, twist, rogue, landau, ceil, rwave, sphere, pts, chord, places, rot, cover, steps, prod, seesaw, filter, cancel, verify, w);
            }

            yield return null;
        }
    }

    static void PrCircle(LiveMesh m, Vector3 c, float r, Color col, float w, int sides = 24)
    {
        Vector3 prev = c + Vector3.right * r;
        for (int i = 1; i <= sides; i++)
        {
            float a = i * 2f * Mathf.PI / sides;
            Vector3 p = c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f) * r;
            m.Seg(prev, p, col, w);
            prev = p;
        }
    }

    static void PrDisc(LiveMesh m, Vector3 c, float r, Color col, int sides = 14)
    {
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * 2f * Mathf.PI / sides, a1 = (i + 1) * 2f * Mathf.PI / sides;
            Vector3 p0 = c + new Vector3(Mathf.Cos(a0), Mathf.Sin(a0), 0f) * r;
            Vector3 p1 = c + new Vector3(Mathf.Cos(a1), Mathf.Sin(a1), 0f) * r;
            m.Quad(c, p0, p1, c, col);
        }
    }

    static void PrRect(LiveMesh m, Vector3 bl, Vector3 tr, Color col, float w)
    {
        Vector3 br = new(tr.x, bl.y, bl.z), tl = new(bl.x, tr.y, bl.z);
        m.Seg(bl, br, col, w);
        m.Seg(br, tr, col, w);
        m.Seg(tr, tl, col, w);
        m.Seg(tl, bl, col, w);
    }

    void PrDraw(PrScene s, float sep, float twist, float rogue, float landau, float ceil, float rwave,
        float sphere, float pts, float chord, float places, float rot,
        float cover, float steps, float prod,
        float seesaw, float filter, float cancel, float verify, float w)
    {
        Vector3 o = GrhProofOrigin;
        s.Fill.Begin();
        s.Lines.Begin();
        s.Accent.Begin();

        // =========================================================================
        // P0: Quadratic-Twist Separation & One-Sided Landau Ceiling (at o)
        // =========================================================================
        s.P0Title.TextField.alpha = sep;
        s.P0StripLabel.TextField.alpha = sep;
        s.P0BoxLabel.TextField.alpha = twist;
        s.P0RogueLabel.TextField.alpha = rogue;
        s.P0ChartTitle.TextField.alpha = landau;
        s.P0CeilLabel.TextField.alpha = ceil;
        s.P0WaveLabel.TextField.alpha = rwave;

        if (sep > .01f)
        {
            // Critical strip box: x in [-16, 16] representing sigma in [0.5, 1.0], y in [4, 21]
            Vector3 bl = o + new Vector3(-16f, 4f, 0f), tr = o + new Vector3(16f, 21f, 0f);
            Color ax = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * sep);
            PrRect(s.Lines, bl, tr, ax, w);
            // Critical line Re s = 1/2 (left edge in gold)
            s.Lines.Seg(bl + Vector3.back * .05f, new Vector3(bl.x, tr.y, -.05f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, sep), w * 2f);
            // Gold zeros of L(s, psi) on the line
            float[] gy = { 6.2f, 9.5f, 12.1f, 15.3f, 18.6f };
            foreach (float y in gy) PrDisc(s.Fill, o + new Vector3(-16f, y, -.08f), .55f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, sep));
            // Large-sieve cleared rectangle [beta, 1] x [4, 21] (beta = 0.65 -> x = -6.4)
            float bx = -6.4f;
            if (twist > .01f)
            {
                s.Fill.Quad(o + new Vector3(bx, 4f, .03f), o + new Vector3(16f, 4f, .03f), o + new Vector3(16f, 21f, .03f), o + new Vector3(bx, 21f, .03f),
                    new Color(GrhGreen.r, GrhGreen.g, GrhGreen.b, .10f * twist));
                PrRect(s.Lines, o + new Vector3(bx, 4f, -.04f), o + new Vector3(16f, 21f, -.04f), new Color(GrhGreen.r, GrhGreen.g, GrhGreen.b, .85f * twist), w * 1.2f);
                // Cyan twist zeros pushed OUTSIDE the rectangle (onto the critical line and above T)
                float[] cy = { 7.6f, 11.0f, 14.2f, 17.1f, 19.8f };
                foreach (float y in cy)
                {
                    float xPos = Mathf.Lerp(-2f, -14.8f, twist);
                    PrCircle(s.Lines, o + new Vector3(xPos, y, -.08f), .55f, new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, twist), w * 1.5f, 16);
                }
            }
            if (rogue > .01f)
            {
                // Rogue zero of L(s, psi) at beta = 0.72 (x = -1.9, y = 12.5) — isolated!
                Vector3 rp = o + new Vector3(-1.5f, 12.5f, -.12f);
                PrCircle(s.Accent, rp, .9f, new Color(GrhRed.r, GrhRed.g, GrhRed.b, rogue), w * 2.2f, 24);
                PrDisc(s.Fill, rp, .4f, new Color(GrhRed.r, GrhRed.g, GrhRed.b, .65f * rogue));
            }
        }

        if (landau > .01f)
        {
            // Lower chart: x in [-20, 20] (log y), y in [-21, -5] relative to o
            Vector3 c0 = o + new Vector3(-20f, -21f, 0f), c1 = o + new Vector3(20f, -5f, 0f);
            float midY = o.y - 14.5f;
            Color ax = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * landau);
            s.Lines.Seg(c0, new Vector3(c1.x, c0.y, 0f), ax, w);
            s.Lines.Seg(c0, new Vector3(c0.x, c1.y, 0f), ax, w);
            s.Lines.Seg(new Vector3(c0.x, midY, 0f), new Vector3(c1.x, midY, 0f), new Color(1f, 1f, 1f, .35f * landau), w * .7f);

            // Actual decaying R_{q0}(y) curve (bright cyan-gold oscillation decaying like y^(-1/2))
            Vector3 prev = default;
            const int N = 120;
            for (int i = 0; i <= N; i++)
            {
                float u = i / (float)N;
                float px = Mathf.Lerp(c0.x, c1.x, u);
                float env = 5.4f * Mathf.Exp(-1.55f * u);
                float py = midY + env * (0.65f * Mathf.Cos(14.13f * u * 1.4f) + 0.35f * Mathf.Cos(21.02f * u * 1.4f));
                Vector3 p = new(px, py, -.06f);
                if (i > 0) s.Lines.Seg(prev, p, new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, landau), w * 2.1f);
                prev = p;
            }

            // One-sided ceiling y^(beta - 1) (dashed bright gold upper envelope, clean subtle forbidden tint)
            if (ceil > .01f)
            {
                Vector3 pPrev = default;
                for (int i = 0; i <= N; i++)
                {
                    float u = i / (float)N;
                    float px = Mathf.Lerp(c0.x, c1.x, u);
                    float py = midY + 6.4f * Mathf.Exp(-1.15f * u) + .6f;
                    Vector3 p = new(px, py, -.07f);
                    if (i > 0)
                    {
                        if (i % 4 == 0)
                            s.Fill.Quad(pPrev, p, new Vector3(p.x, c1.y, .03f), new Vector3(pPrev.x, c1.y, .03f),
                                new Color(GrhGold.r, GrhGold.g, GrhGold.b, .06f * ceil));
                        if (i % 3 != 0) s.Lines.Seg(pPrev, p, new Color(GrhGold.r, GrhGold.g, GrhGold.b, ceil), w * 2.4f);
                    }
                    pPrev = p;
                }
            }

            // Rogue zero wave breaking through the ceiling
            if (rwave > .01f)
            {
                Vector3 pPrev = default;
                for (int i = 0; i <= N; i++)
                {
                    float u = i / (float)N;
                    float px = Mathf.Lerp(c0.x, c1.x, u);
                    float amp = 1.8f * Mathf.Exp(1.38f * u);
                    float py = Mathf.Clamp(midY + amp * Mathf.Cos(14.13f * u * 1.2f - .6f), c0.y + .4f, c1.y - .3f);
                    Vector3 p = new(px, py, -.12f);
                    if (i > 0) s.Accent.Seg(pPrev, p, new Color(GrhRed.r, GrhRed.g, GrhRed.b, rwave), w * 2.6f);
                    pPrev = p;
                }
            }
        }

        // =========================================================================
        // P1: Behrend Sphere & Sparse Places Phi_b (at o + (120, 0))
        // =========================================================================
        Vector3 p1 = o + new Vector3(120f, 0f, 0f);
        s.P1Title.TextField.alpha = sphere;
        s.P1ChordLabel.TextField.alpha = chord;
        s.P1PlacesTitle.TextField.alpha = places;
        s.P1WeightLabel.TextField.alpha = places;

        if (sphere > .01f)
        {
            Vector3 sc = p1 + new Vector3(0f, 9.5f, 0f);
            float rad = 11.5f;
            float yaw = rot * 0.65f, pitch = 0.35f;
            Vector3 Proj(Vector3 v)
            {
                float x1 = v.x * Mathf.Cos(yaw) + v.z * Mathf.Sin(yaw);
                float z1 = -v.x * Mathf.Sin(yaw) + v.z * Mathf.Cos(yaw);
                float y2 = v.y * Mathf.Cos(pitch) - z1 * Mathf.Sin(pitch);
                float z2 = v.y * Mathf.Sin(pitch) + z1 * Mathf.Cos(pitch);
                return sc + new Vector3(x1, y2, -z2 * .25f) * rad;
            }
            // Latitude & longitude wireframe
            Color wire = new(GrhBlue.r, GrhBlue.g, GrhBlue.b, .35f * sphere);
            for (int lat = -2; lat <= 2; lat++)
            {
                float phi = lat * Mathf.PI / 6f;
                Vector3 prev = default;
                for (int i = 0; i <= 36; i++)
                {
                    float th = i * 2f * Mathf.PI / 36f;
                    Vector3 q = Proj(new Vector3(Mathf.Cos(phi) * Mathf.Cos(th), Mathf.Sin(phi), Mathf.Cos(phi) * Mathf.Sin(th)));
                    if (i > 0) s.Lines.Seg(prev, q, wire, w * .8f);
                    prev = q;
                }
            }
            for (int lon = 0; lon < 6; lon++)
            {
                float th = lon * Mathf.PI / 6f;
                Vector3 prev = default;
                for (int i = 0; i <= 36; i++)
                {
                    float phi = i * 2f * Mathf.PI / 36f;
                    Vector3 q = Proj(new Vector3(Mathf.Cos(phi) * Mathf.Cos(th), Mathf.Sin(phi), Mathf.Cos(phi) * Mathf.Sin(th)));
                    if (i > 0) s.Lines.Seg(prev, q, wire, w * .8f);
                    prev = q;
                }
            }
            PrCircle(s.Lines, sc, rad, new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, .75f * sphere), w * 1.3f, 48);

            // Lattice points packed on the sphere shell
            if (pts > .01f && s.SpherePts != null)
            {
                int showN = Mathf.CeilToInt(pts * s.SpherePts.Length);
                for (int i = 0; i < showN; i++)
                {
                    Vector3 q = Proj(s.SpherePts[i]);
                    float depth = Mathf.Clamp01(0.55f + (sc.z - q.z) / (rad * .5f));
                    PrDisc(s.Fill, q + Vector3.back * .1f, .42f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, pts * depth), 10);
                }
            }

            // Straight secant line hitting sphere at most twice (never 3-AP!)
            if (chord > .01f)
            {
                Vector3 u1 = Proj(new Vector3(-0.78f, 0.48f, 0.39f).normalized);
                Vector3 u2 = Proj(new Vector3(0.82f, 0.25f, 0.51f).normalized);
                Vector3 dir = (u2 - u1).normalized;
                Vector3 mid = (u1 + u2) * .5f;
                s.Accent.Seg(u1 - dir * 4f, u2 + dir * 4f, new Color(GrhRed.r, GrhRed.g, GrhRed.b, chord), w * 1.6f);
                PrCircle(s.Accent, u1 + Vector3.back * .15f, .9f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, chord), w * 2f, 18);
                PrCircle(s.Accent, u2 + Vector3.back * .15f, .9f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, chord), w * 2f, 18);
                // X mark at midpoint (inside sphere, cannot lie on shell!)
                float k = .75f;
                s.Accent.Seg(mid + new Vector3(-k, -k, -.15f), mid + new Vector3(k, k, -.15f), new Color(GrhRed.r, GrhRed.g, GrhRed.b, chord), w * 2f);
                s.Accent.Seg(mid + new Vector3(-k, k, -.15f), mid + new Vector3(k, -k, -.15f), new Color(GrhRed.r, GrhRed.g, GrhRed.b, chord), w * 2f);
            }
        }

        // Lower strip: cyclotomic places Phi and sparse gold subset Phi_b
        if (places > .01f)
        {
            int nPlaces = 32;
            float x0 = -20f, x1 = 20f, baseY = -21.5f;
            s.Lines.Seg(p1 + new Vector3(x0, baseY, 0f), p1 + new Vector3(x1, baseY, 0f), new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, places), w);
            // Sparse 3-AP-free indices inside 0..31 (e.g. Stanley / Behrend-like subset: 0,1,3,4,9,10,12,13,27,28,30,31)
            HashSet<int> sparse = new() { 0, 1, 3, 4, 9, 10, 12, 13, 27, 28, 30, 31 };
            for (int i = 0; i < nPlaces; i++)
            {
                float px = Mathf.Lerp(x0 + .8f, x1 - .8f, i / (float)(nPlaces - 1));
                bool isB = sparse.Contains(i);
                float h = isB ? 5.6f * places : 1.1f * places;
                Color col = isB ? new Color(GrhGold.r, GrhGold.g, GrhGold.b, places) : new Color(GrhBlue.r, GrhBlue.g, GrhBlue.b, .45f * places);
                s.Lines.Seg(p1 + new Vector3(px, baseY, -.05f), p1 + new Vector3(px, baseY + h, -.05f), col, isB ? w * 2.8f : w * 1.4f);
                if (isB) PrDisc(s.Fill, p1 + new Vector3(px, baseY + h, -.08f), .45f, col, 10);
            }
        }

        // =========================================================================
        // P2: Theorem B Greedy Coverage & Twisted-Lattice Product Formula (at o + (240, 0))
        // =========================================================================
        Vector3 p2 = o + new Vector3(240f, 0f, 0f);
        s.P2Title.TextField.alpha = cover;
        s.P2CoverStat.TextField.alpha = cover;
        s.P2ProdTitle.TextField.alpha = prod;
        s.P2ProdEq.TextField.alpha = prod;
        s.P2ProdSub.TextField.alpha = prod;
        foreach (TextBox tb in s.P2BlockTags) if (tb != null) tb.TextField.alpha = prod;

        if (cover > .01f && s.TilePos != null)
        {
            Vector3 mc = p2 + new Vector3(0f, 12f, 0f);
            PrCircle(s.Lines, mc, 11.4f, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * cover), w * 1.3f, 48);
            int curStep = Mathf.FloorToInt(steps + 0.001f);
            int covered = 0;
            Color[] stepCols = { GrhGold, GrhCyan, GrhBlue, GrhGreen, GrhViolet, new Color(1f, .7f, .35f), new Color(.55f, .95f, .8f), new Color(.75f, .82f, 1f) };
            for (int i = 0; i < s.TilePos.Length; i++)
            {
                int ts = s.TileStep[i];
                bool isCov = ts > 0 && ts <= curStep;
                if (isCov) covered++;
                Color tc = isCov ? stepCols[(ts - 1) % stepCols.Length] : GrhRed;
                float a = isCov ? (ts == curStep ? 1f : .72f) : .88f;
                Vector3 pos = mc + new Vector3(s.TilePos[i].x, s.TilePos[i].y, -.05f);
                PrDisc(s.Fill, pos, isCov ? .72f : .68f, new Color(tc.r, tc.g, tc.b, a * cover), 8);
            }
            float pct = 100f * covered / s.TilePos.Length;
            s.P2CoverStat.TextField.text = curStep == 0
                ? "target space V<sub>Y</sub>:  0% covered"
                : curStep >= 8
                    ? $"8 greedy translates:  {pct:0.0}% covered  ·  red sliver ≤ 4/b²"
                    : $"translate {curStep} of 8:  {pct:0.0}% covered";
        }

        if (prod > .01f)
        {
            // Stacked visual blocks of the product formula (y around -18.5)
            float yBar = -18.5f, bh = 2.4f;
            void Block(float x0, float x1, Color col, string label)
            {
                Vector3 bl = p2 + new Vector3(x0, yBar - bh * .5f, -.04f), tr = p2 + new Vector3(x1, yBar + bh * .5f, -.04f);
                s.Fill.Quad(bl, new Vector3(tr.x, bl.y, bl.z), tr, new Vector3(bl.x, tr.y, bl.z), new Color(col.r, col.g, col.b, .28f * prod));
                PrRect(s.Lines, bl, tr, new Color(col.r, col.g, col.b, .95f * prod), w * 1.4f);
            }
            Block(-21f, -8f, GrhGold, "cov(y)");
            Block(-7.2f, 1.5f, GrhCyan, "2 ind(y)");
            Block(2.3f, 10.5f, GrhViolet, "sliver");
            Block(11.3f, 21f, GrhGreen, "b_vol");
            // Zero threshold arrow
            s.Lines.Seg(p2 + new Vector3(-22f, yBar - 2.3f, -.05f), p2 + new Vector3(22f, yBar - 2.3f, -.05f), new Color(1f, 1f, 1f, .5f * prod), w);
        }

        // =========================================================================
        // P3: Seesaw Chains, U_theta Filter & Great Cancellation (at o + (360, 0))
        // =========================================================================
        Vector3 p3 = o + new Vector3(360f, 0f, 0f);
        s.P3Title.TextField.alpha = Mathf.Max(seesaw, Mathf.Clamp01(cancel));
        s.P3SeesawX.TextField.alpha = seesaw;
        s.P3SeesawY.TextField.alpha = seesaw;
        s.P3FilterLabel.TextField.alpha = filter;

        if (seesaw > .01f)
        {
            float yTop = 19.5f, yBot = 13.5f;
            int nodes = 5;
            for (int i = 0; i < nodes; i++)
            {
                float x = Mathf.Lerp(-17f, 17f, i / (float)(nodes - 1));
                Vector3 tx = p3 + new Vector3(x, yTop, -.05f);
                Vector3 ty = p3 + new Vector3(x, yBot, -.05f);
                PrCircle(s.Lines, tx, 1.3f, new Color(GrhGold.r, GrhGold.g, GrhGold.b, seesaw), w * 1.6f, 20);
                PrCircle(s.Lines, ty, 1.3f, new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, seesaw), w * 1.6f, 20);
                if (i < nodes - 1)
                {
                    float nx = Mathf.Lerp(-17f, 17f, (i + 1) / (float)(nodes - 1));
                    s.Lines.Seg(tx + Vector3.right * 1.4f, p3 + new Vector3(nx - 1.4f, yTop, -.05f), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .8f * seesaw), w * 1.2f);
                    s.Lines.Seg(ty + Vector3.right * 1.4f, p3 + new Vector3(nx - 1.4f, yBot, -.05f), new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, .8f * seesaw), w * 1.2f);
                }
            }
            // Seesaw diagonal links (X0 -> Y0 Poincaré P and Xm -> Ym restriction)
            s.Accent.Seg(p3 + new Vector3(-17f, yTop - 1.4f, -.08f), p3 + new Vector3(-17f, yBot + 1.4f, -.08f), new Color(1f, 1f, 1f, .9f * seesaw), w * 1.8f);
            s.Accent.Seg(p3 + new Vector3(17f, yTop - 1.4f, -.08f), p3 + new Vector3(17f, yBot + 1.4f, -.08f), new Color(1f, 1f, 1f, .9f * seesaw), w * 1.8f);

            // False-lift orthogonal filter U_theta
            if (filter > .01f)
            {
                Vector3 fc = p3 + new Vector3(0f, 7.6f, -.08f);
                // Vertical orthogonal projector wall
                s.Lines.Seg(fc + new Vector3(-12f, 0f, 0f), fc + new Vector3(12f, 0f, 0f), new Color(GrhViolet.r, GrhViolet.g, GrhViolet.b, filter), w * 1.8f);
                // Red false-lift arrows blocked (fading out), violet true-lift passing through
                for (int k = -1; k <= 1; k += 2)
                {
                    Vector3 f0 = fc + new Vector3(k * 7f, 2.2f, 0f), f1 = fc + new Vector3(k * 7f, 0.3f, 0f);
                    s.Accent.Seg(f0, f1, new Color(GrhRed.r, GrhRed.g, GrhRed.b, filter * .85f), w * 1.5f);
                    s.Accent.Seg(f1 + new Vector3(-.6f, -.6f, 0f), f1 + new Vector3(.6f, .6f, 0f), new Color(GrhRed.r, GrhRed.g, GrhRed.b, filter), w * 1.6f);
                    s.Accent.Seg(f1 + new Vector3(-.6f, .6f, 0f), f1 + new Vector3(.6f, -.6f, 0f), new Color(GrhRed.r, GrhRed.g, GrhRed.b, filter), w * 1.6f);
                }
            }
        }

        // Lower half: The Great Cancellation (pr.cancel 0..4)
        float cFloor = Mathf.Clamp01(cancel);
        float cCeil = Mathf.Clamp01(cancel - 1f);
        float cZap = Mathf.Clamp01(cancel - 2f);
        float cRes = Mathf.Clamp01(cancel - 3f);

        float towerStay = 1f - Mathf.SmoothStep(0f, 1f, cZap);
        s.P3FloorTag.TextField.alpha = cFloor * towerStay;
        s.P3CeilTag.TextField.alpha = cCeil * towerStay;
        s.P3CancelBanner.TextField.alpha = Mathf.Clamp01(Mathf.Sin(cZap * Mathf.PI) * 1.6f) * (1f - cRes);
        s.P3ResultEq.TextField.alpha = cRes;
        s.P3ResultSub.TextField.alpha = cRes;

        if (cFloor > .01f && towerStay > .01f)
        {
            float baseY = -19.5f, towerH = 14.5f;
            // Left tower: Theorem C floor = d_T * M (gold) minus 3 d_T L (tiny cyan cap)
            float hL = towerH * cFloor;
            Vector3 lb0 = p3 + new Vector3(-16f, baseY, -.04f), lt0 = p3 + new Vector3(-6f, baseY + hL, -.04f);
            s.Fill.Quad(lb0, new Vector3(lt0.x, lb0.y, lb0.z), lt0, new Vector3(lb0.x, lt0.y, lb0.z), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .35f * towerStay));
            PrRect(s.Lines, lb0, lt0, new Color(GrhGold.r, GrhGold.g, GrhGold.b, towerStay), w * 1.8f);

            // Right tower: Theorems A+B ceiling = d_T * M (gold) minus n*m*rem (red notch)
            if (cCeil > .01f)
            {
                float hR = towerH * cCeil;
                Vector3 rb0 = p3 + new Vector3(6f, baseY, -.04f), rt0 = p3 + new Vector3(16f, baseY + hR, -.04f);
                s.Fill.Quad(rb0, new Vector3(rt0.x, rb0.y, rb0.z), rt0, new Vector3(rb0.x, rt0.y, rt0.z), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .35f * towerStay));
                PrRect(s.Lines, rb0, rt0, new Color(GrhGold.r, GrhGold.g, GrhGold.b, towerStay), w * 1.8f);
                // Inequality sign "≤" between them
                s.Lines.Seg(p3 + new Vector3(-2f, baseY + 7.5f, -.05f), p3 + new Vector3(2f, baseY + 9.2f, -.05f), new Color(1f, 1f, 1f, cCeil * towerStay), w * 2f);
                s.Lines.Seg(p3 + new Vector3(-2f, baseY + 7.5f, -.05f), p3 + new Vector3(2f, baseY + 5.8f, -.05f), new Color(1f, 1f, 1f, cCeil * towerStay), w * 2f);
                s.Lines.Seg(p3 + new Vector3(-2f, baseY + 4.4f, -.05f), p3 + new Vector3(2f, baseY + 4.4f, -.05f), new Color(1f, 1f, 1f, cCeil * towerStay), w * 2f);
            }

            // Flash beam canceling both d_T * M towers identically
            if (cZap > .01f && cZap < .99f)
            {
                float flash = Mathf.Sin(cZap * Mathf.PI);
                s.Accent.Seg(p3 + new Vector3(-18f, baseY + towerH * .5f, -.12f), p3 + new Vector3(18f, baseY + towerH * .5f, -.12f),
                    new Color(1f, 1f, 1f, flash), w * (3f + 4f * flash));
            }
        }

        if (cRes > .01f)
        {
            // Glowing result box for m * rem <= f a log^5 b
            Vector3 rbl = p3 + new Vector3(-22f, -20.5f, -.04f), rtr = p3 + new Vector3(22f, -6.2f, -.04f);
            s.Fill.Quad(rbl, new Vector3(rtr.x, rbl.y, rbl.z), rtr, new Vector3(rbl.x, rtr.y, rbl.z), new Color(GrhGold.r, GrhGold.g, GrhGold.b, .10f * cRes));
            PrRect(s.Lines, rbl, rtr, new Color(GrhGold.r, GrhGold.g, GrhGold.b, .9f * cRes), w * 1.8f);
        }

        // =========================================================================
        // P4: Independent Lean 4 Verification Ledger (at o + (480, 0))
        // =========================================================================
        Vector3 p4 = o + new Vector3(480f, 0f, 0f);
        float vTitle = Mathf.Clamp01(verify * 2f);
        s.P4Title.TextField.alpha = vTitle;
        if (vTitle > .01f)
            s.Lines.Seg(p4 + new Vector3(-25f, 21.8f, 0f), p4 + new Vector3(25f, 21.8f, 0f), new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * vTitle), w * 1.3f);

        for (int r = 0; r < 6; r++)
        {
            float ra = Mathf.Clamp01(verify - r);
            s.P4Left[r].TextField.alpha = ra;
            s.P4Right[r].TextField.alpha = ra;
            if (ra > .01f)
            {
                float yRule = 17.5f - r * 7.5f - 5.2f;
                Color rc = r == 4 ? new Color(GrhGreen.r, GrhGreen.g, GrhGreen.b, .45f * ra) : new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .4f * ra);
                s.Lines.Seg(p4 + new Vector3(-25f, yRule, 0f), p4 + new Vector3(25f, yRule, 0f), rc, w * .8f);
            }
        }

        s.Fill.End();
        s.Lines.End();
        s.Accent.End();
    }

    Vector3 GrhProofPoint(string part)
    {
        Vector3 o = GrhProofOrigin;
        return part switch
        {
            "rogue" => o + new Vector3(-1.5f, 12.5f, -.2f),
            "ceil" => o + new Vector3(0f, -10.5f, -.2f),
            "sphere" => o + new Vector3(120f, 9.5f, -.2f),
            "places" => o + new Vector3(120f, -18f, -.2f),
            "cover" => o + new Vector3(240f, 12f, -.2f),
            "prod" => o + new Vector3(240f, -18.5f, -.2f),
            "seesaw" => o + new Vector3(360f, 16.5f, -.2f),
            "cancel" => o + new Vector3(360f, -12.5f, -.2f),
            "verify" => o + new Vector3(480f, 0f, -.2f),
            _ => o,
        };
    }
}
