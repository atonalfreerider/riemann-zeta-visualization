using System;
using System.Collections;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

/// <summary>
/// The card of the grh segments (exp:grh:card): the two claimed proofs of the Generalized Riemann Hypothesis that appeared on
/// 20 November 2026, side by side, row by row. (A) Levent Alpöge working with Claude, an AI: a four-page note and a Lean
/// formalization in fourteen archive parts; (B) Alessandro Maria Masullo, "The Music of the Primes": 940 pages, nearly
/// twelve years of work. The series calls them "the machine" (a human working with an AI) and "the man" (a human); the first card's
/// headers name the people. The card takes no side: both columns have the same sizes, weight, outline and brightness, and
/// neither colour says right or wrong (no gold, no red): column A blue (GrhBlue), column B orange (1, .62, .28), each header
/// its column's colour taken 30 % toward white and set bold.
///
/// Three cards in the plane of the page, card k centred at O + (0, 60k) (O = GrhCardOrigin), each inside the box
/// [−31, 31] × [60k − 23, 60k + 23] (in a tall frame, whose text LabelBoost makes 1.3 times larger, inside ±28 of 60k): a
/// small grey title (18) over a table of a header row (26, bold) and five rows (22). Cards 0 and 1 have two columns 29 wide
/// either side of the card's centre line, a thin grey rule between them, the cells left-aligned 1.2 in from their column's
/// edge; card 2 is one column 58 wide, white and centred. Thin grey rules between the rows, a firmer one under the header.
/// The layout comes from TMP's own measurements at set-up (GvLayout): every cell is wrapped into the fewest lines that fit its
/// column, at its preferred break ('^' in the texts below) when that fits, never at a no-break space ('~'); a row whose one
/// cell wraps breaks its neighbour at its own '^' too, so the two read in parallel; the header rows are all as tall as the
/// tallest header and every other row at least two cell lines tall, so the three cards keep one rhythm; and if the tallest
/// card would not fit its box, all the text shrinks in steps of 3 % until it does.
///
/// Parameters (exp:tw; every one is read every frame):
///   gv.card0, gv.card1, gv.card2   0 … 6 (default 0): card k. Its title fades in over 0 … .5, its header row over .5 … 1 and
///                                  row r (r = 1 … 5) over r + .5 … r + 1, the rules beside each row with it; so easing the
///                                  parameter from 0 to 6 reveals the card in order, 1 shows the title and the headers, and 6
///                                  shows it all (easing it back down takes the rows away from the bottom up).
/// No verbs of its own. Groups, for exp:mute, exp:focus and exp:pulse by name: "GRH Card K title", "GRH Card K rules",
/// "GRH Card K left" and "GRH Card K right" for K = 0, 1, and "GRH Card 2 title", "GRH Card 2 rules", "GRH Card 2 both"
/// ("GRH Card K" takes a whole card, "GRH Card" all three; the empty group "GRH Card" itself keeps the frame loop alive).
/// The labels are named "title", "header" and "row 1" … "row 5", for exp:mute:GROUP/PART.
/// Callouts: exp:callgrh:card/PART (GrhCardPoint).
/// </summary>
public partial class SacksSpiral
{
    const string GvGroup = "GRH Card";
    const int GvCards = 3, GvRows = 5;              // five rows under each header
    const float GvPitch = 60f;                       // card k is centred at O + (0, GvPitch·k)
    const float GvColW = 29f, GvMargin = 1.2f;       // a column's width, and its cells' text in from its edges
    const float GvPad = .75f, GvTitleGap = 1.1f;     // above and below each row's text; between the title and the table
    const float GvMaxH = 44f, GvMaxHTall = 54f;      // the tallest a card may be, title to last row (box ±23, tall ±28)
    const float GvTitleSize = 18f, GvHeadSize = 26f, GvCellSize = 22f; // font sizes before LabelBoost
    const float GvFill = .985f;                      // a cell is wrapped to this share of its width (a hair of slack)
    const int GvMaxLines = 4;
    const float GvHeadLift = .3f;                    // the headers' colour, this far toward white
    const char GvNbsp = (char)0xA0;                  // what '~' in the texts becomes: a no-break space

    static readonly Color GvOrange = new(1f, .62f, .28f);
    static readonly Color GvWhite = new(.92f, .93f, 1f);
    static readonly Color GvTitleGrey = new(.66f, .68f, .78f);
    static readonly string[] GvKeys = { "gv.card0", "gv.card1", "gv.card2" };
    static readonly string[] GvTitles = { "two claims, one day:  20 November 2026", "two roads", "where they meet" };

    // [card][row][column]; row 0 is the header; card 2 has one column. '^' marks the preferred line break, '~' a no-break space
    static readonly string[][][] GvText =
    {
        new[]
        {
            new[] { "Levent~Alpöge,^with~Claude", "Alessandro Masullo" },
            new[] { "a human working^with~an~AI", "a human,^with his advisor’s~help" },
            new[] { "a 4-page note +^Lean~code in~14~parts", "a 940-page manuscript" },
            new[] { "about six weeks,^by~its~timeline", "nearly twelve~years" },
            new[] { "RH, and^the~generalized~RH", "GRH for every^Hecke~L-function" },
            new[] { "not yet checked^by~anyone~outside", "not yet checked^by~anyone~outside" },
        },
        new[]
        {
            new[] { "Alpöge,~with~Claude", "Masullo" },
            new[] { "starts from finite~fields^(Stepanov)", "starts from a trace~formula^(Connes,~Deninger)" },
            new[] { "repeated roots,^from~√X~theta~lifts", "primes as loops,^orbital~bases" },
            new[] { "says Guinand–Weil^“had~the~sign”", "intro: no Weil~positivity;^last~chapter~cites~it" },
            // the exponent ½ at 75 % of the text (a superscript's half size × 150 %): at half size the digits of the fraction
            // glyph would be too small to read
            new[] { "the~½:~√X lifts,^like~a~stack’s~height", "the~½:~|x|<sup><size=150%>½</size></sup>^in~the~measure" },
            new[] { "function fields:^the~model", "function fields:^“no”" },
        },
        new[]
        {
            new[] { "both" },
            new[] { "Weil’s explicit~formula:^primes~against~zeros" },
            new[] { "theta~functions^(theta~lifts~/~adelic~θ-functions)" },
            new[] { "Hecke characters,^taken~together" },
            new[] { "RH over finite~fields (Weil,~Deligne):^a~model~for~one, an~analogy~for~the~other" },
            new[] { "neither verified yet" },
        },
    };

    /// <summary>A pooled label: its alpha and active state are written only when they change, so a mute or a focus holds.</summary>
    class GvLabel
    {
        public TextBox Box;
        public float Alpha = -1f;
        public bool On = true;
    }

    class GvCard
    {
        public Vector3 C;                                   // the card's centre
        public bool Wide;                                   // one column across both (card 2)
        public int Cols;
        public Transform TitleG, RulesG, LeftG, RightG;     // RightG is null on the wide card (LeftG is its "both")
        public LiveMesh Rules;
        public GvLabel Title;
        public readonly GvLabel[,] Cells = new GvLabel[GvRows + 1, 2];
        public readonly float[] Top = new float[GvRows + 1], Bottom = new float[GvRows + 1]; // world y of each row's edges
        public readonly float[] RowA = new float[GvRows + 1];                                // each row's alpha as drawn
        public float TitleY, Height;
        public int Sig = int.MinValue;                      // the parameter (× 512) and the width the rules were built for
        public float SigW = -1f;
    }

    class GvScene
    {
        public Transform Root;
        public readonly GvCard[] Cards = new GvCard[GvCards];
        public float W;                                     // the rules' width unit, from the zoom
    }

    GvScene gvScene;

    // ---- set-up --------------------------------------------------------------------------------------------------------

    /// <summary>exp:grh:card: build the three cards (all hidden until their parameters rise), lay them out, start the loop.</summary>
    void GrhCardInit()
    {
        ClearTweens("gv.");
        // a second set-up replaces the first: its groups go (with the rules' meshes; TMP disposes of its own), and its loop
        // stops on seeing a new scene
        Transform root = ExpRoot();
        for (int i = root.childCount - 1; i >= 0; i--)
        {
            Transform g = root.GetChild(i);
            if (!g.name.StartsWith(GvGroup, StringComparison.Ordinal)) continue;
            foreach (MeshFilter mf in g.GetComponentsInChildren<MeshFilter>(true))
                if (mf.sharedMesh != null && mf.GetComponent<TMP_Text>() == null) Destroy(mf.sharedMesh);
            Destroy(g.gameObject);
        }

        GvScene s = new() { Root = ExpGroup(GvGroup).transform };
        gvScene = s;
        for (int k = 0; k < GvCards; k++) s.Cards[k] = GvBuildCard(k);
        GvLayout(s);
        StartCoroutine(GvLoop(s));
    }

    GvCard GvBuildCard(int k)
    {
        string name = GvGroup + " " + k.ToString(CultureInfo.InvariantCulture);
        GvCard c = new() { C = GrhCardOrigin + new Vector3(0f, GvPitch * k, 0f), Wide = GvText[k][0].Length == 1 };
        c.Cols = c.Wide ? 1 : 2;
        c.TitleG = ExpGroup(name + " title").transform;
        c.RulesG = ExpGroup(name + " rules").transform;
        c.LeftG = ExpGroup(name + (c.Wide ? " both" : " left")).transform;
        if (!c.Wide) c.RightG = ExpGroup(name + " right").transform;
        c.Rules = new LiveMesh(c.RulesG, "rules", Factory.NoGlow, -6);
        c.Title = GvTag(c.TitleG, "title", GvTitles[k], c.C, GvTitleSize, GvTitleGrey, TextAlignmentOptions.Center, false);
        for (int r = 0; r <= GvRows; r++)
            for (int col = 0; col < c.Cols; col++)
            {
                Color tint = c.Wide ? r == 0 ? Color.white : GvWhite : col == 0 ? GrhBlue : GvOrange;
                if (r == 0 && !c.Wide) tint = Color.Lerp(tint, Color.white, GvHeadLift);
                c.Cells[r, col] = GvTag(col == 0 ? c.LeftG : c.RightG, r == 0 ? "header" : "row " + r.ToString(CultureInfo.InvariantCulture),
                    GvResolve(GvText[k][r][col], false), c.C, r == 0 ? GvHeadSize : GvCellSize, tint,
                    c.Wide ? TextAlignmentOptions.Center : TextAlignmentOptions.Left, r == 0);
            }

        return c;
    }

    GvLabel GvTag(Transform g, string name, string text, Vector3 pos, float size, Color col, TextAlignmentOptions align, bool bold)
    {
        TextBox t = ExpLabelWide(g, text, pos, size, col, align);
        t.name = name;
        if (bold) t.TextField.fontStyle = FontStyles.Bold;
        Outline(t.TextField);
        return new GvLabel { Box = t };
    }

    /// <summary>
    /// Lay the three cards out from TMP's measurements (see the summary at the top): wrap every cell at the current scale,
    /// size the rows, and shrink the scale by 3 % while a cell is wider than its column or a card taller than GvMaxH
    /// (GvMaxHTall in a tall frame, where the frame's width sets the fit and leaves the card about 60 units of height).
    /// </summary>
    static void GvLayout(GvScene s)
    {
        float maxH = Tall ? GvMaxHTall : GvMaxH, scale = 1f, two = 0f, head = 0f;
        string[,,] text = new string[GvCards, GvRows + 1, 2];
        float[,] need = new float[GvCards, GvRows + 1];
        float[] titleH = new float[GvCards];
        string[] cell = new string[2];
        float[] cw = new float[2], ch = new float[2];
        int[] cl = new int[2];
        for (int attempt = 0; ; attempt++)
        {
            bool fits = true;
            for (int k = 0; k < GvCards; k++)
            {
                GvCard c = s.Cards[k];
                TMP_Text tt = c.Title.Box.TextField;
                tt.fontSize = GvTitleSize * LabelBoost * scale;
                Vector2 tv = GvMeasure(tt, GvTitles[k]);
                titleH[k] = tv.y;
                if (tv.x > 2f * GvColW) fits = false;
                float width = (c.Wide ? 2f * GvColW : GvColW) - 2f * GvMargin;
                for (int r = 0; r <= GvRows; r++)
                {
                    for (int col = 0; col < c.Cols; col++)
                    {
                        TMP_Text tf = c.Cells[r, col].Box.TextField;
                        tf.fontSize = (r == 0 ? GvHeadSize : GvCellSize) * LabelBoost * scale;
                        cell[col] = GvWrap(tf, GvText[k][r][col], width * GvFill, out cw[col], out ch[col], out cl[col]);
                    }

                    // a row whose one cell wraps breaks the other at its own '^' too, when that fits: the two read in parallel
                    if (c.Cols == 2 && (cl[0] > 1) != (cl[1] > 1))
                    {
                        int one = cl[0] > 1 ? 1 : 0;
                        string raw = GvText[k][r][one];
                        if (raw.IndexOf('^') >= 0)
                        {
                            string marked = GvResolve(raw, true);
                            Vector2 mv = GvMeasure(c.Cells[r, one].Box.TextField, marked);
                            if (mv.x <= width * GvFill)
                            {
                                cell[one] = marked;
                                cw[one] = mv.x;
                                ch[one] = mv.y;
                            }
                        }
                    }

                    float hr = 0f;
                    for (int col = 0; col < c.Cols; col++)
                    {
                        text[k, r, col] = cell[col];
                        if (cw[col] > width) fits = false;
                        hr = Mathf.Max(hr, ch[col]);
                    }

                    need[k, r] = hr + 2f * GvPad * scale;
                }
            }

            // the least height of a row: two lines of a cell (measured on a cell label at the cells' size)
            two = GvMeasure(s.Cards[0].Cells[1, 0].Box.TextField, "Ag\nAg").y + 2f * GvPad * scale;
            head = 0f;
            for (int k = 0; k < GvCards; k++) head = Mathf.Max(head, need[k, 0]);
            for (int k = 0; k < GvCards; k++)
                if (GvTotal(titleH[k], head, two, need, k, scale) > maxH)
                    fits = false;
            if (fits || attempt >= 20) break; // twenty steps make .54: never reached for these texts
            scale *= .97f;
        }

        // each card's block centred on its centre: the title, the gap, then the rows downward
        for (int k = 0; k < GvCards; k++)
        {
            GvCard c = s.Cards[k];
            c.Height = GvTotal(titleH[k], head, two, need, k, scale);
            float top = c.C.y + c.Height * .5f, z = c.C.z - .1f;
            c.TitleY = top - titleH[k] * .5f;
            c.Title.Box.TextField.text = GvTitles[k];
            c.Title.Box.transform.position = new Vector3(c.C.x, c.TitleY, z);
            float y = top - titleH[k] - GvTitleGap * scale;
            for (int r = 0; r <= GvRows; r++)
            {
                float h = r == 0 ? head : Mathf.Max(two, need[k, r]);
                c.Top[r] = y;
                c.Bottom[r] = y - h;
                for (int col = 0; col < c.Cols; col++)
                {
                    TextBox b = c.Cells[r, col].Box;
                    b.TextField.text = text[k, r, col];
                    float x = c.Wide ? c.C.x : c.C.x + (col == 0 ? -GvColW : 0f) + GvMargin;
                    b.transform.position = new Vector3(x, y - .5f * h, z); // the text block is centred on its row (Middle)
                }

                y -= h;
            }
        }
    }

    /// <summary>Card k's height: its title, the gap, the header row and the five rows (each at least two lines).</summary>
    static float GvTotal(float titleH, float head, float two, float[,] need, int k, float scale)
    {
        float total = titleH + GvTitleGap * scale + head;
        for (int r = 1; r <= GvRows; r++) total += Mathf.Max(two, need[k, r]);
        return total;
    }

    /// <summary>
    /// A cell's text, its markers resolved, for a column <paramref name="width"/> wide at the label's current size, measured
    /// on the label itself: on one line if it fits; else broken at its '^' if that fits; else broken at its spaces (never at a
    /// no-break one) into the fewest lines that fit, choosing the cut whose widest line is narrowest. If even GvMaxLines lines
    /// are too wide, <paramref name="w"/> says so and the caller shrinks the text. <paramref name="w"/>, <paramref name="h"/>
    /// and <paramref name="lines"/>: the result's widest line, height and number of lines.
    /// </summary>
    static string GvWrap(TMP_Text tf, string raw, float width, out float w, out float h, out int lines)
    {
        string one = GvResolve(raw, false);
        Vector2 v = GvMeasure(tf, one);
        w = v.x;
        h = v.y;
        lines = 1;
        if (w <= width) return one;
        if (raw.IndexOf('^') >= 0)
        {
            string marked = GvResolve(raw, true);
            Vector2 mv = GvMeasure(tf, marked);
            if (mv.x <= width)
            {
                w = mv.x;
                h = mv.y;
                lines = 1;
                foreach (char ch in marked)
                    if (ch == '\n') lines++;
                return marked;
            }
        }

        string[] words = one.Split(' ');
        string best = one;
        int[] start = new int[GvMaxLines + 1];
        for (int n = 2; n <= Mathf.Min(GvMaxLines, words.Length); n++)
        {
            // every cut of the words into n lines (line i holds the words start[i] … start[i + 1] − 1), like an odometer
            for (int i = 0; i < n; i++) start[i] = i;
            start[n] = words.Length;
            string pick = one;
            float pw = float.MaxValue, ph = h;
            while (true)
            {
                string t = GvJoin(words, start, n);
                Vector2 m = GvMeasure(tf, t);
                if (m.x < pw)
                {
                    pick = t;
                    pw = m.x;
                    ph = m.y;
                }

                int j = n - 1;
                while (j >= 1 && start[j] >= words.Length - (n - j)) j--;
                if (j < 1) break;
                start[j]++;
                for (int i = j + 1; i < n; i++) start[i] = start[i - 1] + 1;
            }

            best = pick;
            w = pw;
            h = ph;
            lines = n;
            if (pw <= width) break;
        }

        return best;
    }

    /// <summary>The words, with a line break before each start[1 … n − 1] and spaces elsewhere.</summary>
    static string GvJoin(string[] words, int[] start, int n)
    {
        StringBuilder b = new();
        for (int i = 0; i < n; i++)
        {
            if (i > 0) b.Append('\n');
            for (int j = start[i]; j < start[i + 1]; j++)
            {
                if (j > start[i]) b.Append(' ');
                b.Append(words[j]);
            }
        }

        return b.ToString();
    }

    /// <summary>A text's markers resolved: '~' a no-break space, '^' a line break (<paramref name="breaks"/>) or a space.</summary>
    static string GvResolve(string raw, bool breaks) => raw.Replace('^', breaks ? '\n' : ' ').Replace('~', GvNbsp);

    /// <summary>A label's preferred size (its widest line, its height) with <paramref name="text"/> at its current size.</summary>
    static Vector2 GvMeasure(TMP_Text tf, string text)
    {
        tf.text = text;
        return tf.GetPreferredValues();
    }

    // ---- the frame loop ------------------------------------------------------------------------------------------------

    bool GrhCardCommand(string verb, string[] args) => false;

    IEnumerator GvLoop(GvScene s)
    {
        while (s == gvScene && s.Root != null)
        {
            GvUpdate(s);
            yield return null;
        }
    }

    void GvUpdate(GvScene s)
    {
        // every parameter, every frame (a key never read would jump on its first tween instead of easing)
        float v0 = Tw(GvKeys[0], 0f), v1 = Tw(GvKeys[1], 0f), v2 = Tw(GvKeys[2], 0f);
        GvZoom(s);
        GvCardUpdate(s, s.Cards[0], v0);
        GvCardUpdate(s, s.Cards[1], v1);
        GvCardUpdate(s, s.Cards[2], v2);
    }

    /// <summary>
    /// Line widths follow the zoom a little (as SqUpdate's), from the camera's distance to the nearest card, changed only when
    /// that moves by more than 6 %, so the camera's drift does not rebuild the rules every frame.
    /// </summary>
    static void GvZoom(GvScene s)
    {
        Camera cam = Camera.main;
        float dist = float.MaxValue;
        if (cam != null)
        {
            Vector3 cp = cam.transform.position;
            for (int k = 0; k < GvCards; k++) dist = Mathf.Min(dist, Vector3.Distance(cp, s.Cards[k].C));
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

    /// <summary>Card c at parameter v: its labels' alphas (written on a change only) and its rules (rebuilt on a change only).</summary>
    static void GvCardUpdate(GvScene s, GvCard c, float v)
    {
        v = Mathf.Clamp(v, 0f, GvRows + 1f);
        for (int r = 0; r <= GvRows; r++) c.RowA[r] = Mathf.Clamp01((v - r - .5f) * 2f);
        GvShow(c.Title, Mathf.Clamp01(v * 2f));
        for (int r = 0; r <= GvRows; r++)
            for (int col = 0; col < c.Cols; col++)
                GvShow(c.Cells[r, col], c.RowA[r]);

        // the rules, while their group stands (exp:clearchild may take it away)
        if (c.RulesG == null) return;
        int sig = Mathf.RoundToInt(v * 512f);
        if (sig == c.Sig && s.W == c.SigW) return;
        c.Sig = sig;
        c.SigW = s.W;
        GvRules(c, s.W);
    }

    /// <summary>
    /// Card c's rules at its rows' alphas: the rule between the columns down each row as the row comes, a firmer rule under
    /// the header (with the header), a fainter one above each later row (with that row). The wide card has no column rule.
    /// </summary>
    static void GvRules(GvCard c, float w)
    {
        LiveMesh m = c.Rules;
        m.Begin();
        float x0 = c.C.x - GvColW, x1 = c.C.x + GvColW, z = c.C.z;
        for (int r = 0; r <= GvRows; r++)
        {
            float a = c.RowA[r];
            if (a <= .002f) continue;
            if (!c.Wide) m.Seg(new Vector3(c.C.x, c.Top[r], z), new Vector3(c.C.x, c.Bottom[r], z), GvRule(.7f * a), w * .8f);
            if (r == 0) m.Seg(new Vector3(x0, c.Bottom[0], z), new Vector3(x1, c.Bottom[0], z), GvRule(.85f * a), w);
            else if (r >= 2) m.Seg(new Vector3(x0, c.Top[r], z), new Vector3(x1, c.Top[r], z), GvRule(.5f * a), w * .7f);
        }

        m.End();
    }

    static Color GvRule(float a) => new(GrhAxis.r, GrhAxis.g, GrhAxis.b, a);

    /// <summary>A label's alpha; inactive when faded out. Written only on a change, so an exp:mute or exp:focus holds.</summary>
    static void GvShow(GvLabel l, float a)
    {
        if (l == null || l.Box == null) return;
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

    // ---- callouts ------------------------------------------------------------------------------------------------------

    /// <summary>
    /// A point of the cards for a callout (exp:callgrh:card/PART), lifted a little toward the camera: card:K the card's
    /// centre; card:K/title its title's centre; card:K/row:R/left and card:K/row:R/right the centre of row R's left or right
    /// cell (R = 0 is the header row, 1 … 5 the rows below it; "header" stands for row:0; on card 2, whose rows are one wide
    /// cell, both give that cell's centre); card:K/row:R the row's centre. An action splits at ':', so in exp:callgrh write
    /// the numbers after '=', '_', '#', '@', '.' or nothing: card/card=1/row=3/left, card/card1/row3/right, card/card2/title.
    /// Anything else (an unknown word, a card or row out of range, or the cards not built): the origin O.
    /// </summary>
    Vector3 GrhCardPoint(string part)
    {
        Vector3 o = GrhCardOrigin;
        GvScene s = gvScene;
        if (s == null || string.IsNullOrEmpty(part)) return o;
        int card = -1, row = -1, side = 0; // side: −1 the left cell, 1 the right cell, 0 the row's centre
        bool title = false;
        foreach (string piece in part.Trim().ToLowerInvariant().Split('/'))
        {
            string t = piece.Trim();
            if (t.Length == 0) continue;
            int i = 0;
            while (i < t.Length && char.IsLetter(t[i])) i++;
            string word = t.Substring(0, i);
            while (i < t.Length && ":=_#@. ".IndexOf(t[i]) >= 0) i++;
            bool has = int.TryParse(t.Substring(i), NumberStyles.Integer, CultureInfo.InvariantCulture, out int n);
            switch (word)
            {
                case "card" when has: card = n; break;
                case "row" when has: row = n; break;
                case "header" when i == t.Length:
                case "head" when i == t.Length: row = 0; break;
                case "title" when i == t.Length: title = true; break;
                case "left" when i == t.Length: side = -1; break;
                case "right" when i == t.Length: side = 1; break;
                default: return o;
            }
        }

        if (card < 0 || card >= GvCards || row > GvRows) return o;
        GvCard c = s.Cards[card];
        Vector3 lift = Vector3.back * .1f;
        if (title) return new Vector3(c.C.x, c.TitleY, c.C.z) + lift;
        if (row < 0) return side == 0 ? c.C + lift : o;
        float x = c.Wide ? c.C.x : c.C.x + side * GvColW * .5f;
        return new Vector3(x, .5f * (c.Top[row] + c.Bottom[row]), c.C.z) + lift;
    }
}
