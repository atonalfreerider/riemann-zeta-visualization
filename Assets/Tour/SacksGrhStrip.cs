using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// The strip world of the segments on the claimed proof (exp:grh:strip): the human proof's key move (Masullo §1.4.8, §1.7.2),
/// as a faithful cartoon. Functions on the idele class group are measured with a Hardy–Sobolev norm ‖·‖_{a,b} whose
/// completion becomes, under the Mellin transform, holomorphic functions on the strip |σ| &lt; a about the critical line
/// (σ = Re s − ½): evaluation at a zero is continuous only inside it, so the spectral side of the trace formula counts only
/// the zeros with |Re ρ − ½| &lt; a, while the other side (the primes) does not depend on a. A zero off the line would be
/// counted for wide strips and dropped for narrow ones, and the two sides could not balance for every a &gt; 0.
/// Two pictures in the plane of the page at O = GrhStripOrigin (x to the right, y up, the camera looking down +z):
///   P1, centred at O       the critical strip, σ at x = 20σ (Re s = 0 at x = −10, Re s = 1 at x = 10) and the height t at
///                          y = t from 0 to 52; the first ten zeros on the line, the ghost pair ¾ + 34.5i and ¼ + 34.5i, and
///                          the band |σ| &lt; a
///   P2, round O + (44, 20) the balance: a post at x = 44 from y = 0 to 24, a beam 30 long pivoting at its top, two pans 7
///                          wide on strings 6 long; the primes (one gold square per prime ≤ 13) in the left pan, the zeros in
///                          the band (one gold disc each, the ghost pair two red ones) in the right pan
/// Parameters (exp:tw:gt.KEY:TO:SECONDS; every one is read every frame):
///   gt.strip   0 … 1 (0): the strip: its edges Re s = 0 and 1 (grey), a faint fill, the critical line (gold, dashed), the
///              ticks t = 10 … 50 at the left and "Re s = 0", "½", "1" under the bottom edge
///   gt.zeros   0 … 10 (0): the first ten zeros ½ + iγ_k (Main's zeros) appear one by one, the last with the fraction
///   gt.ghost   0 … 1 (0): the hypothetical pair off the line at t = 34.5 (β from GrhData.GhostBeta) and its red label
///   gt.a       0 … 0.5 (0.5): the band's half-width in units of σ
///   gt.band    0 … 1 (0): the band x ∈ (−20a, 20a) over the whole height, translucent cyan with crisp edges, and its
///              label at its top, "‖·‖_a:  |Re s − ½| &lt; a = 0.35" with the live value of gt.a (two decimals)
///   gt.balance 0 … 1 (0): the balance, its two stacks and the labels under the pans
///   gt.hold    0 … 1 (0): at 1 the beam stays level whatever is missing; let go, it tips (eased) where the camera can see it
///   gt.verdict 0 … 1 (0): the verdict above the beam: "balanced for every a" (white) while level, "unbalanced: …" (red)
///              once tipped (its alpha also × gt.balance)
/// A dot inside the band (|σ| &lt; a; the zeros on the line are inside every band) is drawn bright with a soft ring; outside
/// it is hollow and faint (25 %), "invisible to the trace" (that note fades in under the ghost's label). The ghost pair
/// (|σ| = ¼) is outside once a ≤ ¼. Its two red discs then leave the right pan and the beam tips 9° per disc missing
/// (× gt.ghost): the right pan rises, the left falls. The tilt and the ghost's fade in or out of the band are eased
/// exponentially in time (about .6 s and .45 s to settle).
/// Groups (exp:mute, exp:focus, exp:pulse take them by name): "GRH Strip lines", "GRH Strip band", "GRH Strip zeros",
/// "GRH Strip ghost", "GRH Strip balance", "GRH Strip left", "GRH Strip right", "GRH Strip verdict" (and the empty
/// "GRH Strip" that keeps the frame loop alive). Callouts: exp:callgrh:strip/PART (GrhStripPoint). Verbs:
/// exp:grh:stripflare:PART[:RADIUS[:SECONDS]] (a white flare at a callout part) and exp:grh:stripsnap (the eased tilt and
/// fade jump to where the parameters put them).
/// </summary>
public partial class SacksSpiral
{
    // ---- layout, in world units from O; the page is the XY plane --------------------------------------------------------
    // P1: x = 20σ, y = t from 0 to 52; the ticks of t every 10 at the left edge, each a unit long
    const float GtSx = 20f, GtTop = 52f, GtTickLen = 1f;
    const int GtTickStep = 10, GtZeroMax = 10;
    const float GtGhostT = 34.5f;
    // the dots (radius), their soft rings, the critical line's dashes
    const float GtDot = .45f, GtRing = .75f, GtDash = 1f, GtGap = .7f;
    // P2: the post, the beam, the pans (7 wide at the rim, 5 at the floor, 1.3 deep) on strings 6 long from the beam's end to
    // the rim's corners, so the rim hangs √(6² − 3.5²) = 4.87 below the end
    const float GtPostX = 44f, GtPostTop = 24f, GtBeamHalf = 15f, GtBeamThick = .5f;
    const float GtPanHalf = 3.5f, GtFloorHalf = 2.5f, GtPanDepth = 1.3f, GtStringLen = 6f;
    // the pans' contents: squares and discs .8 across, .95 apart along a row, the rows .9 apart
    const float GtItem = .4f, GtPitch = .95f, GtRowPitch = .9f;
    const int GtPrimeMax = 13;
    // the tilt: 9° per ghost disc missing from the right pan; the time constants of the easing (seconds)
    const float GtDegPerDisc = 9f, GtTiltTau = .2f, GtInTau = .15f;
    // the labels: the ghost's to the right of the strip (x 10.8 … 22 at most), the balance's right of x = 25 (so that a
    // close shot of either picture, framed 6 % wide in a tall frame, does not cut a label of the other), the verdicts' lower
    // edges
    const float GtGhostLabelX = 10.8f, GtGhostLabelW = 11.2f, GtP2Left = 25f, GtLevelBottom = 27f, GtTippedBottom = 30.6f;
    // label sizes (font size before LabelBoost)
    const float GtTickSize = 13f, GtReSize = 16f, GtBandSize = 16f, GtGhostSize = 12.5f, GtNoteSize = 11f, GtPanSize = 14f;
    const float GtLevelSize = 16f, GtTippedSize = 15f;
    const string GtGroup = "GRH Strip";
    const long GtSeed = 1469598103934665603L;

    // the ghost's distance from the line, ¾ − ½ (its mirror's is −¼)
    static readonly float GtGhostSigma = (float)(GrhData.GhostBeta - .5);
    static readonly float GtDrop = Mathf.Sqrt(GtStringLen * GtStringLen - GtPanHalf * GtPanHalf);
    // the middles of the two pictures, for the zoom that sets the line widths
    static readonly Vector3 GtP1Mid = new(0f, 26f, 0f), GtP2Mid = new(GtPostX, 18f, 0f);

    // (literals only: the static initialisers of other files of this partial class, GrhCyan's among them, may run later)
    static readonly Color GtWhite = new(.86f, .88f, .96f), GtStringCol = new(.72f, .75f, .88f, .85f);
    static readonly Color GtStripFill = new(.55f, .6f, .85f, .06f);
    static readonly Color GtPanFill = new(.7f, .75f, .95f, .16f), GtBeamCol = new(.86f, .88f, .96f, .95f);
    static readonly Color GtNoteCol = new(1f, .55f, .5f);

    static readonly Vector3[] GtCircle14 = GtUnitCircle(14), GtCircle20 = GtUnitCircle(20), GtCircle28 = GtUnitCircle(28);
    // the places in the pans, in the order they fill: rows from the floor up, each from its middle outward (so the right pan's
    // tenth zero caps it in the middle and the ghost pair, when it is there, flanks it)
    static readonly Vector2[] GtLeftSlots = GtSlots(new[] { 3, 2, 1 }), GtRightSlots = GtSlots(new[] { 5, 4, 3 });

    /// <summary>A pooled label: moved and faded only when that changes, so a mute or a focus on it holds.</summary>
    class GtLabel
    {
        public TextBox Box;
        public float Alpha = -1f, W, H; // W, H: its size in world units as measured at set-up
        public bool On = true;
        public Vector3 At;
    }

    class GtScene
    {
        public Vector3 O;
        public Transform Root, LinesG, BandG, ZerosG, GhostG, BalanceG, LeftG, RightG, VerdictG;
        public LiveMesh Strip, Crit, Band, Zeros, Ghost, Balance, Left, Right;
        public readonly List<Mesh> Meshes = new();
        public GtLabel[] Ticks;
        public GtLabel Re0, ReHalf, Re1, BandTag, GhostTag, GhostNote, LeftTag, RightTag, Level, Tipped;

        // data: the first ten zeros' heights γ_k, the number of primes ≤ 13
        public float[] Gamma = new float[0];
        public int Primes;

        // eased state: the beam's tilt (degrees, counter-clockwise: the right end up) and how far the ghost pair is inside
        // the band (1 in, 0 out)
        public float Tilt, GhostIn;
        public bool Primed;

        // the line width (log-quantised step, value) and the band label's value as written (hundredths of a)
        public int Wq = Mathf.RoundToInt(Mathf.Log(.15f) * 25f);
        public float W = .15f;
        public int AText = -1;

        public long SigStrip = long.MinValue, SigBand = long.MinValue, SigZeros = long.MinValue, SigGhost = long.MinValue;
        public long SigBalance = long.MinValue, SigLeft = long.MinValue, SigRight = long.MinValue;
        public float FadeStrip = -1f, FadeCrit = -1f, FadeBand = -1f, FadeBalance = -1f, FadeLeft = -1f, FadeRight = -1f;
    }

    GtScene gtWorld;

    // ---- set-up --------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:strip: build both pictures (all hidden until their parameters rise) and start the frame loop.</summary>
    void GrhStripInit()
    {
        ClearTweens("gt.");
        // a second set-up replaces the first: its groups go, with the meshes its LiveMeshes own; its loop stops on seeing
        // a new scene
        if (gtWorld != null)
            foreach (Mesh mesh in gtWorld.Meshes)
                if (mesh != null) Destroy(mesh);
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (g.name.StartsWith(GtGroup, StringComparison.Ordinal)) Destroy(g.gameObject);
        }

        GtScene s = new() { O = GrhStripOrigin };
        gtWorld = s;

        // the first ten zeros of ζ, ½ + iγ_k, and the primes ≤ 13
        double[] zs = Main.Instance != null ? Main.Instance.zetaZeroValues : null;
        int nz = zs == null ? 0 : Math.Min(GtZeroMax, zs.Length);
        s.Gamma = new float[nz];
        for (int k = 0; k < nz; k++) s.Gamma[k] = (float)zs[k];
        ExpEnsureSieve(GtPrimeMax + 1);
        for (int n = 2; n <= GtPrimeMax; n++)
            if (ExpPrime(n)) s.Primes++;

        s.Root = ExpGroup(GtGroup).transform;
        GtBuildStripPicture(s);
        GtBuildBalancePicture(s);
        StartCoroutine(GtWorldLoop(s));
    }

    void GtBuildStripPicture(GtScene s)
    {
        Vector3 o = s.O;
        s.LinesG = ExpGroup(GtGroup + " lines").transform;
        s.Strip = GtMesh(s, s.LinesG, "strip", Factory.NoGlow, -12);
        s.Crit = GtMesh(s, s.LinesG, "critical line", Factory.SoftGlowIntensity, -10);
        // the ticks of t at the left, their numbers right-aligned just past them
        List<GtLabel> ticks = new();
        for (int t = GtTickStep; t < GtTop; t += GtTickStep)
            ticks.Add(GtTag(s.LinesG, t.ToString(CultureInfo.InvariantCulture), GtP(o, -GtSx * .5f - GtTickLen - .5f, t, .2f), GtTickSize,
                GrhAxis, TextAlignmentOptions.Right));
        s.Ticks = ticks.ToArray();
        // under the bottom edge, a unit below it: "Re s = 0" with its 0 under the line Re s = 0 (half a digit, .278 em, past
        // the label's right end), "½" and "1" centred under theirs
        s.Re0 = GtTag(s.LinesG, "Re s = 0", o, GtReSize, GrhAxis, TextAlignmentOptions.Right);
        float yb = -1f - s.Re0.H * .5f, em = GtReSize * LabelBoost * .1f;
        GtMove(s.Re0, GtP(o, -GtSx * .5f + .278f * em, yb, .2f));
        s.ReHalf = GtTag(s.LinesG, "½", GtP(o, 0f, yb, .2f), GtReSize, GrhGold, TextAlignmentOptions.Center);
        s.Re1 = GtTag(s.LinesG, "1", GtP(o, GtSx * .5f, yb, .2f), GtReSize, GrhAxis, TextAlignmentOptions.Center);

        // the band, and its label a unit above the strip's top (its text follows gt.a)
        s.BandG = ExpGroup(GtGroup + " band").transform;
        s.Band = GtMesh(s, s.BandG, "band", Factory.NoGlow, -11);
        s.BandTag = GtTag(s.BandG, GtBandText(50), o, GtBandSize, GrhCyan, TextAlignmentOptions.Center, 40f);
        GtMove(s.BandTag, GtP(o, 0f, GtTop + 1f + s.BandTag.H * .5f, .2f));

        s.ZerosG = ExpGroup(GtGroup + " zeros").transform;
        s.Zeros = GtMesh(s, s.ZerosG, "zeros", Factory.GlowIntensity, -8);

        // the ghost pair; its label to the right of the strip, its middle line level with the pair, and under it the note for
        // when the pair is outside the band (both narrow, between x = 10.8 and 22: clear of the line Re s = 1 and of the
        // balance)
        s.GhostG = ExpGroup(GtGroup + " ghost").transform;
        s.Ghost = GtMesh(s, s.GhostG, "ghost pair", Factory.GlowIntensity, -8);
        s.GhostTag = GtTag(s.GhostG, "if a zero\nsat at ¾\n(its mirror at ¼)", o, GtGhostSize, GrhRed, TextAlignmentOptions.Left, GtGhostLabelW);
        GtMove(s.GhostTag, GtP(o, GtGhostLabelX, GtGhostT, .2f));
        s.GhostNote = GtTag(s.GhostG, "invisible\nto the trace", o, GtNoteSize, GtNoteCol, TextAlignmentOptions.Left, GtGhostLabelW);
        GtMove(s.GhostNote, GtP(o, GtGhostLabelX, GtGhostT - s.GhostTag.H * .5f - .45f - s.GhostNote.H * .5f, .2f));
    }

    void GtBuildBalancePicture(GtScene s)
    {
        Vector3 o = s.O;
        s.BalanceG = ExpGroup(GtGroup + " balance").transform;
        s.Balance = GtMesh(s, s.BalanceG, "balance", Factory.SoftGlowIntensity, -9);

        // the pans' contents and the labels under them (placed with the pans, every time the beam moves)
        s.LeftG = ExpGroup(GtGroup + " left").transform;
        s.Left = GtMesh(s, s.LeftG, "primes", Factory.SoftGlowIntensity, -7);
        s.LeftTag = GtTag(s.LeftG, "primes:  the loops\n<size=80%>(+ fixed terms; the same for every a)</size>", o, GtPanSize, GrhGold,
            TextAlignmentOptions.Center, 15f);
        s.RightG = ExpGroup(GtGroup + " right").transform;
        s.Right = GtMesh(s, s.RightG, "zeros in the strip", Factory.SoftGlowIntensity, -7);
        s.RightTag = GtTag(s.RightG, "zeros in the strip", o, GtPanSize, GrhGold, TextAlignmentOptions.Center, 14f);

        // the verdicts above the beam, centred on the post: the level one just above the level beam, the tipped one above the
        // raised end of a beam tipped 18° (28.6), clear of the beam where it passes under the label's corner
        s.VerdictG = ExpGroup(GtGroup + " verdict").transform;
        s.Level = GtTag(s.VerdictG, "balanced for every a", o, GtLevelSize, Color.white, TextAlignmentOptions.Center, 26f);
        GtMove(s.Level, GtP(o, GtPostX, GtLevelBottom + s.Level.H * .5f, .2f));
        s.Tipped = GtTag(s.VerdictG, "<b>unbalanced:</b>\nif the formula holds for every a,\nno zero can sit off the line", o, GtTippedSize,
            GrhRed, TextAlignmentOptions.Center, 26f);
        GtMove(s.Tipped, GtP(o, GtPostX, GtTippedBottom + s.Tipped.H * .5f, .2f));
    }

    LiveMesh GtMesh(GtScene s, Transform g, string name, float glow, int order)
    {
        LiveMesh m = new(g, name, glow, order);
        MeshFilter mf = m.Renderer.GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null) s.Meshes.Add(mf.sharedMesh);
        return m;
    }

    /// <summary>A label (outlined, so it reads over a glow), sized down to <paramref name="maxW"/> units if wider, measured.</summary>
    GtLabel GtTag(Transform g, string text, Vector3 pos, float size, Color col, TextAlignmentOptions align, float maxW = 0f)
    {
        TextBox t = ExpLabelWide(g, text, pos, size, col, align);
        Outline(t.TextField, .2f);
        Vector2 pv = t.TextField.GetPreferredValues();
        if (maxW > 0f && pv.x > maxW)
        {
            t.TextField.fontSize *= maxW / pv.x;
            pv = t.TextField.GetPreferredValues();
        }

        return new GtLabel { Box = t, At = pos, W = pv.x, H = pv.y };
    }

    static string GtBandText(int hundredths) =>
        "‖·‖<sub>a</sub>:  |Re s − ½| < a = " + (hundredths / 100.0).ToString("0.00", CultureInfo.InvariantCulture);

    // ---- the frame loop ------------------------------------------------------------------------------------------------

    IEnumerator GtWorldLoop(GtScene s)
    {
        while (s == gtWorld && s.Root != null)
        {
            GtUpdate(s);
            yield return null;
        }
    }

    void GtUpdate(GtScene s)
    {
        // every key, every frame (a key first read late would jump on its first tween instead of easing)
        float strip = Tw("gt.strip", 0f), zeros = Tw("gt.zeros", 0f), ghost = Tw("gt.ghost", 0f), a = Tw("gt.a", .5f);
        float band = Tw("gt.band", 0f), balance = Tw("gt.balance", 0f), verdict = Tw("gt.verdict", 0f), hold = Tw("gt.hold", 0f);
        strip = Mathf.Clamp01(strip);
        zeros = Mathf.Clamp(zeros, 0f, s.Gamma.Length);
        ghost = Mathf.Clamp01(ghost);
        a = Mathf.Clamp(a, 0f, .5f);
        band = Mathf.Clamp01(band);
        balance = Mathf.Clamp01(balance);
        verdict = Mathf.Clamp01(verdict);

        // the logic: the trace sees a zero only inside the band. Each ghost disc that should be in the right pan (× gt.ghost)
        // but fell outside tips the beam 9°; the zeros on the line are inside every band, so they never go missing
        bool rightIn = GtInside(GtGhostSigma, a), leftIn = GtInside(-GtGhostSigma, a);
        float missing = ghost * ((rightIn ? 0f : 1f) + (leftIn ? 0f : 1f));
        // gt.hold keeps the beam level while the camera is elsewhere, so the tip can happen on camera once it is let go
        // ...and keeps the ghost's two discs in the right pan, so they drop out on camera when it is let go
        float tiltTo = GtDegPerDisc * missing * (1f - Mathf.Clamp01(hold)), inTo = (rightIn && leftIn) || hold > .5f ? 1f : 0f;
        if (!s.Primed)
        {
            s.Primed = true;
            s.Tilt = tiltTo;
            s.GhostIn = inTo;
        }
        else
        {
            float dt = Time.deltaTime;
            s.Tilt = GtEase(s.Tilt, tiltTo, dt, GtTiltTau, .01f);
            s.GhostIn = GtEase(s.GhostIn, inTo, dt, GtInTau, .002f);
        }

        GtZoom(s);
        // each piece only while its group stands (exp:clearchild may take one away)
        if (s.LinesG != null) GtStrip(s, strip);
        if (s.BandG != null) GtBand(s, band, a);
        if (s.ZerosG != null) GtZeros(s, zeros);
        if (s.GhostG != null) GtGhost(s, ghost);
        if (s.BalanceG != null) GtBalance(s, balance);
        if (s.LeftG != null) GtLeft(s, balance);
        if (s.RightG != null) GtRight(s, balance, zeros, ghost);
        if (s.VerdictG != null) GtVerdict(s, balance, verdict);
    }

    /// <summary>Inside the band |σ| &lt; a (a point on the line is inside every band; one on the band's edge is outside).</summary>
    static bool GtInside(float sigma, float a) => sigma == 0f || Mathf.Abs(sigma) < a - 1e-4f;

    /// <summary>Exponential smoothing toward <paramref name="to"/> with time constant <paramref name="tau"/> (scaled time).</summary>
    static float GtEase(float v, float to, float dt, float tau, float snap)
    {
        if (dt > 0f) v += (to - v) * (1f - Mathf.Exp(-dt / tau));
        return Mathf.Abs(to - v) < snap ? to : v;
    }

    /// <summary>
    /// Line widths follow the zoom a little (as SqUpdate's), from the camera's distance to the nearer picture or to where it
    /// looks at the page, in steps of 4 % with a margin, so the camera's drift does not rebuild the meshes every frame.
    /// </summary>
    void GtZoom(GtScene s)
    {
        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 cp = cam.transform.position, f = cam.transform.forward;
        float d = Mathf.Min(Vector3.Distance(cp, s.O + GtP1Mid), Vector3.Distance(cp, s.O + GtP2Mid));
        if (f.z > .2f)
        {
            float along = (s.O.z - cp.z) / f.z;
            Vector3 hit = cp + f * along;
            if (along > 0f && hit.x > s.O.x - 60f && hit.x < s.O.x + 120f && Mathf.Abs(hit.y - s.O.y - 26f) < 90f) d = Mathf.Min(d, along);
        }

        if (d > 900f) return; // looking at another world: keep the widths
        float q = Mathf.Log(Mathf.Clamp(d * .0019f, .02f, 2f)) * 25f;
        if (Mathf.Abs(q - s.Wq) <= .75f) return;
        s.Wq = Mathf.RoundToInt(q);
        s.W = Mathf.Exp(s.Wq / 25f);
    }

    // ---- P1: the strip, the band, the zeros, the ghost pair --------------------------------------------------------------

    void GtStrip(GtScene s, float strip)
    {
        GtFade(s.Strip.Renderer, ref s.FadeStrip, strip);
        GtFade(s.Crit.Renderer, ref s.FadeCrit, strip);
        if (s.Wq != s.SigStrip)
        {
            s.SigStrip = s.Wq;
            Vector3 o = s.O;
            float w = s.W, x0 = -GtSx * .5f, x1 = GtSx * .5f;
            Color grey = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .9f);
            LiveMesh m = s.Strip;
            m.Begin();
            // the faint fill first (under the lines), the edges Re s = 0 and 1, the real axis between them, the ticks of t
            m.Quad(GtP(o, x0, 0f), GtP(o, x1, 0f), GtP(o, x1, GtTop), GtP(o, x0, GtTop), GtStripFill);
            m.Seg(GtP(o, x0, 0f), GtP(o, x0, GtTop), grey, w);
            m.Seg(GtP(o, x1, 0f), GtP(o, x1, GtTop), grey, w);
            m.Seg(GtP(o, x0, 0f), GtP(o, x1, 0f), new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .45f), w * .7f);
            for (int t = GtTickStep; t < GtTop; t += GtTickStep) m.Seg(GtP(o, x0, t), GtP(o, x0 - GtTickLen, t), grey, w * .8f);
            m.End();

            // the critical line Re s = ½, dashed
            m = s.Crit;
            m.Begin();
            for (float y = 0f; y < GtTop; y += GtDash + GtGap) m.Seg(GtP(o, 0f, y), GtP(o, 0f, Mathf.Min(y + GtDash, GtTop)), GrhGold, w * 1.3f);
            m.End();
        }

        foreach (GtLabel t in s.Ticks) GtShow(t, strip);
        GtShow(s.Re0, strip);
        GtShow(s.ReHalf, strip);
        GtShow(s.Re1, strip);
    }

    void GtBand(GtScene s, float band, float a)
    {
        GtFade(s.Band.Renderer, ref s.FadeBand, band);
        long sig = GtMix(GtMix(GtSeed, GtKey(a, 10000f)), s.Wq);
        if (sig != s.SigBand)
        {
            s.SigBand = sig;
            Vector3 o = s.O;
            float x = GtSx * a;
            LiveMesh m = s.Band;
            m.Begin();
            if (x > .001f) m.Quad(GtP(o, -x, 0f), GtP(o, x, 0f), GtP(o, x, GtTop), GtP(o, -x, GtTop), new Color(GrhCyan.r, GrhCyan.g, GrhCyan.b, .14f));
            Color edge = new(GrhCyan.r, GrhCyan.g, GrhCyan.b, .95f);
            m.Seg(GtP(o, -x, 0f, .01f), GtP(o, -x, GtTop, .01f), edge, s.W * 1.1f);
            m.Seg(GtP(o, x, 0f, .01f), GtP(o, x, GtTop, .01f), edge, s.W * 1.1f);
            m.End();
        }

        // the live value, two decimals (the text is built only when it changes)
        int h = Mathf.RoundToInt(a * 100f);
        if (h != s.AText && s.BandTag?.Box != null)
        {
            s.AText = h;
            s.BandTag.Box.TextField.text = GtBandText(h);
        }

        GtShow(s.BandTag, band);
    }

    void GtZeros(GtScene s, float zeros)
    {
        long sig = GtMix(GtMix(GtSeed, GtKey(zeros, 1000f)), s.Wq);
        if (sig == s.SigZeros) return;
        s.SigZeros = sig;
        LiveMesh m = s.Zeros;
        m.Begin();
        for (int k = 0; k < s.Gamma.Length; k++)
        {
            float al = Mathf.Clamp01(zeros - k);
            if (al <= .002f) break;
            // on the line, σ = 0: inside every band, so always seen
            GtZeroDot(m, GtP(s.O, 0f, s.Gamma[k], .05f), GrhGold, al, 1f, s.W);
        }

        m.End();
    }

    void GtGhost(GtScene s, float ghost)
    {
        long sig = GtMix(GtMix(GtMix(GtSeed, GtKey(ghost, 1000f)), GtKey(s.GhostIn, 1000f)), s.Wq);
        if (sig != s.SigGhost)
        {
            s.SigGhost = sig;
            LiveMesh m = s.Ghost;
            m.Begin();
            if (ghost > .002f)
            {
                GtZeroDot(m, GtP(s.O, GtSx * GtGhostSigma, GtGhostT, .05f), GrhRed, ghost, s.GhostIn, s.W);
                GtZeroDot(m, GtP(s.O, -GtSx * GtGhostSigma, GtGhostT, .05f), GrhRed, ghost, s.GhostIn, s.W);
            }

            m.End();
        }

        float unseen = 1f - s.GhostIn;
        GtShow(s.GhostTag, ghost * (1f - .4f * unseen));
        GtShow(s.GhostNote, ghost * unseen);
    }

    /// <summary>
    /// A zero's dot as the trace sees it: seen (1) a filled dot with a soft ring round it; unseen (0) hollow, a thin ring at
    /// 25 %; between the two, both, cross-faded.
    /// </summary>
    static void GtZeroDot(LiveMesh m, Vector3 c, Color col, float alpha, float seen, float w)
    {
        if (seen > .002f)
        {
            GtDisc(m, c, GtDot, GtCircle20, new Color(col.r, col.g, col.b, alpha * seen));
            GtRingAt(m, c, GtRing, GtCircle28, new Color(col.r, col.g, col.b, .45f * alpha * seen), Mathf.Min(w * .7f, .16f));
        }

        if (seen < .998f)
            GtRingAt(m, c, GtDot, GtCircle20, new Color(col.r, col.g, col.b, .25f * alpha * (1f - seen)), Mathf.Min(w * .9f, .16f));
    }

    // ---- P2: the balance -----------------------------------------------------------------------------------------------

    /// <summary>The end of the beam on <paramref name="side"/> (−1 left, +1 right), where that pan's strings meet.</summary>
    static Vector3 GtHook(Vector3 o, int side, float tiltDeg)
    {
        float th = tiltDeg * Mathf.Deg2Rad;
        return o + new Vector3(GtPostX + side * GtBeamHalf * Mathf.Cos(th), GtPostTop + side * GtBeamHalf * Mathf.Sin(th), 0f);
    }

    /// <summary>The middle of a pan hanging from <paramref name="hook"/> (halfway between its rim and its floor).</summary>
    static Vector3 GtPanMiddle(Vector3 hook) => hook + Vector3.down * (GtDrop + GtPanDepth * .5f);

    void GtBalance(GtScene s, float balance)
    {
        GtFade(s.Balance.Renderer, ref s.FadeBalance, balance);
        long sig = GtMix(GtMix(GtSeed, GtKey(s.Tilt, 100f)), s.Wq);
        if (sig == s.SigBalance) return;
        s.SigBalance = sig;
        Vector3 o = s.O;
        float w = s.W, th = s.Tilt * Mathf.Deg2Rad;
        Vector3 pivot = GtP(o, GtPostX, GtPostTop), dir = new(Mathf.Cos(th), Mathf.Sin(th), 0f), across = new Vector3(-dir.y, dir.x, 0f) * (GtBeamThick * .5f);
        Vector3 hl = GtHook(o, -1, s.Tilt), hr = GtHook(o, 1, s.Tilt);
        Color grey = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .95f);
        LiveMesh m = s.Balance;
        m.Begin();
        // the foot and the post up to the pivot
        m.Quad(GtP(o, GtPostX - 3.4f, 0f), GtP(o, GtPostX + 3.4f, 0f), GtP(o, GtPostX + 1.4f, 1.1f), GtP(o, GtPostX - 1.4f, 1.1f),
            new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, .55f));
        m.Seg(GtP(o, GtPostX, 0f), pivot, grey, w * 1.6f);
        // the pans, hanging straight down whatever the tilt
        GtPan(m, hl, w);
        GtPan(m, hr, w);
        // the beam, a bar over them, its pivot and its two ends
        m.Quad(hl - across, hr - across, hr + across, hl + across, GtBeamCol);
        GtDisc(m, pivot + Vector3.back * .02f, .5f, GtCircle20, new Color(GrhAxis.r, GrhAxis.g, GrhAxis.b, 1f));
        GtDisc(m, hl + Vector3.back * .02f, .24f, GtCircle14, GtWhite);
        GtDisc(m, hr + Vector3.back * .02f, .24f, GtCircle14, GtWhite);
        m.End();
    }

    /// <summary>A pan on two strings from <paramref name="hook"/> to its rim's corners: a trapezoid, 7 wide at the rim.</summary>
    static void GtPan(LiveMesh m, Vector3 hook, float w)
    {
        float rim = hook.y - GtDrop, floor = rim - GtPanDepth;
        Vector3 a = new(hook.x - GtPanHalf, rim, hook.z), b = new(hook.x + GtPanHalf, rim, hook.z);
        Vector3 c = new(hook.x + GtFloorHalf, floor, hook.z), d = new(hook.x - GtFloorHalf, floor, hook.z);
        m.Seg(hook, a, GtStringCol, w * .7f);
        m.Seg(hook, b, GtStringCol, w * .7f);
        m.Quad(a, b, c, d, GtPanFill);
        m.Seg(a, b, GtWhite, w * 1.1f);
        m.Seg(b, c, GtWhite, w);
        m.Seg(c, d, GtWhite, w);
        m.Seg(d, a, GtWhite, w);
    }

    /// <summary>The centre of the pan item in slot <paramref name="sl"/> (x in pitches from the pan's middle, y its row).</summary>
    static Vector3 GtSlotAt(Vector3 hook, Vector2 sl) =>
        new(hook.x + sl.x * GtPitch, hook.y - GtDrop - GtPanDepth + GtItem + .05f + sl.y * GtRowPitch, hook.z - .06f);

    void GtLeft(GtScene s, float balance)
    {
        GtFade(s.Left.Renderer, ref s.FadeLeft, balance);
        long sig = GtMix(GtSeed, GtKey(s.Tilt, 100f));
        if (sig != s.SigLeft)
        {
            s.SigLeft = sig;
            Vector3 hook = GtHook(s.O, -1, s.Tilt);
            LiveMesh m = s.Left;
            m.Begin();
            // one gold square per prime ≤ 13, the weight W_L = 1 (the same for every a)
            for (int i = 0; i < s.Primes && i < GtLeftSlots.Length; i++)
            {
                Vector3 c = GtSlotAt(hook, GtLeftSlots[i]);
                m.Quad(c + new Vector3(-GtItem, -GtItem, 0f), c + new Vector3(GtItem, -GtItem, 0f), c + new Vector3(GtItem, GtItem, 0f),
                    c + new Vector3(-GtItem, GtItem, 0f), GrhGold);
            }

            m.End();
            // the label under the pan, centred on it but kept right of x = 25 (the strip's labels end by 22)
            if (s.LeftTag?.Box != null)
            {
                float floor = hook.y - GtDrop - GtPanDepth;
                GtMove(s.LeftTag, new Vector3(Mathf.Max(hook.x, s.O.x + GtP2Left + s.LeftTag.W * .5f), floor - .8f - s.LeftTag.H * .5f, hook.z - .2f));
            }
        }

        GtShow(s.LeftTag, balance);
    }

    void GtRight(GtScene s, float balance, float zeros, float ghost)
    {
        GtFade(s.Right.Renderer, ref s.FadeRight, balance);
        long sig = GtMix(GtMix(GtMix(GtMix(GtSeed, GtKey(s.Tilt, 100f)), GtKey(zeros, 1000f)), GtKey(ghost, 1000f)), GtKey(s.GhostIn, 1000f));
        if (sig != s.SigRight)
        {
            s.SigRight = sig;
            Vector3 hook = GtHook(s.O, 1, s.Tilt);
            LiveMesh m = s.Right;
            m.Begin();
            // one gold disc per zero in the band (the zeros shown so far, every one on the line), then the ghost pair's two red
            // discs while it is inside the band
            int slot = 0;
            for (int k = 0; k < s.Gamma.Length && slot < GtRightSlots.Length; k++)
            {
                float al = Mathf.Clamp01(zeros - k);
                if (al <= .002f) break;
                GtDisc(m, GtSlotAt(hook, GtRightSlots[slot++]), GtItem, GtCircle14, new Color(GrhGold.r, GrhGold.g, GrhGold.b, al));
            }

            float ga = ghost * s.GhostIn;
            for (int j = 0; j < 2 && slot < GtRightSlots.Length && ga > .002f; j++)
                GtDisc(m, GtSlotAt(hook, GtRightSlots[slot++]), GtItem, GtCircle14, new Color(GrhRed.r, GrhRed.g, GrhRed.b, ga));
            m.End();
            if (s.RightTag?.Box != null)
            {
                float floor = hook.y - GtDrop - GtPanDepth;
                GtMove(s.RightTag, new Vector3(hook.x, floor - .8f - s.RightTag.H * .5f, hook.z - .2f));
            }
        }

        GtShow(s.RightTag, balance);
    }

    void GtVerdict(GtScene s, float balance, float verdict)
    {
        // tipped from 2° on, fully by 6° (a beam at rest is level, a tipped one leans 18°)
        float tip = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(2f, 6f, Mathf.Abs(s.Tilt)));
        float a = verdict * balance;
        GtShow(s.Level, a * (1f - tip));
        GtShow(s.Tipped, a * tip);
    }

    // ---- callouts and verbs --------------------------------------------------------------------------------------------

    /// <summary>
    /// A point for exp:callgrh:strip/PART, as drawn now and lifted a little toward the camera: zero:K (the K-th zero's dot,
    /// K = 1 … 10), ghost (the ghost ¾ + 34.5i), ghostmirror (its mirror ¼ + 34.5i), band (the band's right edge at t = 46),
    /// line (the critical line at t = 5), beam (the beam's middle, on the pivot), left and right (the middle of each pan).
    /// An action splits at ':', so K may also follow '=', '/', '@', '#', '_' or nothing ("strip/zero=3", "strip/zero3").
    /// Anything else: the origin O.
    /// </summary>
    Vector3 GrhStripPoint(string part)
    {
        GtScene s = gtWorld;
        Vector3 o = s != null ? s.O : GrhStripOrigin, lift = Vector3.back * .1f;
        string p = (part ?? "").Trim().ToLowerInvariant();
        int k = p.Length;
        while (k > 0 && char.IsDigit(p[k - 1])) k--;
        bool has = int.TryParse(p.Substring(k), NumberStyles.Integer, CultureInfo.InvariantCulture, out int num);
        string name = p.Substring(0, k).TrimEnd(':', '=', '/', '@', '#', '_', ',', ' ', '.');
        float tilt = s != null ? s.Tilt : 0f;
        switch (name)
        {
            case "zero":
            {
                int z = has ? num : 1;
                if (s != null) return z >= 1 && z <= s.Gamma.Length ? GtP(o, 0f, s.Gamma[z - 1]) + lift : o;
                double[] zs = Main.Instance != null ? Main.Instance.zetaZeroValues : null;
                return zs != null && z >= 1 && z <= Math.Min(GtZeroMax, zs.Length) ? GtP(o, 0f, (float)zs[z - 1]) + lift : o;
            }
            case "ghost": return GtP(o, GtSx * GtGhostSigma, GtGhostT) + lift;
            case "ghostmirror": return GtP(o, -GtSx * GtGhostSigma, GtGhostT) + lift;
            case "band": return GtP(o, GtSx * Mathf.Clamp(Tw("gt.a", .5f), 0f, .5f), 46f) + lift;
            case "line": return GtP(o, 0f, 5f) + lift;
            case "beam": return GtP(o, GtPostX, GtPostTop) + lift;
            case "left": return GtPanMiddle(GtHook(o, -1, tilt)) + lift;
            case "right": return GtPanMiddle(GtHook(o, 1, tilt)) + lift;
        }

        return o;
    }

    /// <summary>
    /// The strip world's verbs: exp:grh:stripflare:PART[:RADIUS[:SECONDS]] (a white flare at a callout part, the ghost by
    /// default) and exp:grh:stripsnap (the beam's tilt and the ghost's fade jump to their targets on the next frame).
    /// </summary>
    bool GrhStripCommand(string verb, string[] args)
    {
        switch (verb)
        {
            case "stripflare":
            {
                string part = args != null && args.Length > 0 && args[0].Length > 0 ? args[0] : "ghost";
                float radius = args != null && args.Length > 1 && float.TryParse(args[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float rv) ? rv : 1.6f;
                float secs = args != null && args.Length > 2 && float.TryParse(args[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float sv) ? sv : 1.6f;
                Flare(GrhStripPoint(part), radius, secs);
                return true;
            }
            case "stripsnap":
                if (gtWorld != null) gtWorld.Primed = false;
                return true;
        }

        return false;
    }

    // ---- helpers -------------------------------------------------------------------------------------------------------

    /// <summary>The point (x, y) of the page from <paramref name="o"/>, lifted toward the camera by <paramref name="lift"/>.</summary>
    static Vector3 GtP(Vector3 o, float x, float y, float lift = 0f) => o + new Vector3(x, y, -lift);

    static Vector3[] GtUnitCircle(int sides)
    {
        Vector3[] c = new Vector3[sides + 1];
        for (int i = 0; i <= sides; i++)
        {
            float a = i % sides * (Mathf.PI * 2f / sides);
            c[i] = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f);
        }

        return c;
    }

    /// <summary>The slots of rows with these capacities, from the floor up, each row filled from its middle outward.</summary>
    static Vector2[] GtSlots(int[] caps)
    {
        List<Vector2> slots = new();
        for (int r = 0; r < caps.Length; r++)
        {
            int n = caps[r];
            float mid = (n - 1) * .5f;
            int[] idx = new int[n];
            for (int i = 0; i < n; i++) idx[i] = i;
            Array.Sort(idx, (p, q) =>
            {
                int c = Mathf.Abs(p - mid).CompareTo(Mathf.Abs(q - mid));
                return c != 0 ? c : p.CompareTo(q);
            });
            foreach (int i in idx) slots.Add(new Vector2(i - mid, r));
        }

        return slots.ToArray();
    }

    /// <summary>A filled disc in the plane of the page: a fan of triangles.</summary>
    static void GtDisc(LiveMesh m, Vector3 c, float r, Vector3[] unit, Color col)
    {
        for (int i = 0; i + 1 < unit.Length; i++)
        {
            Vector3 p = c + unit[i] * r, q = c + unit[i + 1] * r;
            m.Quad(c, p, q, q, col);
        }
    }

    /// <summary>A ring in the plane of the page, drawn as segments.</summary>
    static void GtRingAt(LiveMesh m, Vector3 c, float r, Vector3[] unit, Color col, float w)
    {
        for (int i = 0; i + 1 < unit.Length; i++) m.Seg(c + unit[i] * r, c + unit[i + 1] * r, col, w);
    }

    static long GtMix(long h, long v) => unchecked((h ^ v) * 1099511628211L);
    static long GtKey(float v, float per) => (long)Mathf.Round(v * per);

    /// <summary>A label's alpha; inactive when faded out. Written only on a change, so an exp:mute or exp:focus holds.</summary>
    static void GtShow(GtLabel l, float a)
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

    static void GtMove(GtLabel l, Vector3 p)
    {
        if (l?.Box == null || p == l.At) return;
        l.At = p;
        l.Box.transform.position = p;
    }

    /// <summary>A whole mesh's alpha through its tint (no rebuild); its renderer off while it is invisible.</summary>
    static void GtFade(Renderer r, ref float cache, float a)
    {
        if (r == null) return;
        bool on = a > .002f;
        if (r.enabled != on) r.enabled = on;
        if (!on || Mathf.Abs(a - cache) <= .001f) return;
        cache = a;
        Factory.SetColor(r, new Color(1f, 1f, 1f, a));
    }
}
