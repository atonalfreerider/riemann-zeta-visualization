using System;
using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

/// <summary>
/// Charts for the segments on the claimed proof of the Riemann Hypothesis (grh1 … grh6): a frame in the plane of the page
/// (x to the right, y up, the camera looking down +z), its data ranges, and helpers that draw axes, ticks, a band and
/// polylines into a LiveMesh, so a chart whose curves grow every frame is still one draw call per layer.
/// </summary>
public partial class SacksSpiral
{
    class GrhChart
    {
        public Vector3 Origin;      // world position of the data point (X0, Y0): the chart's lower-left corner
        public float W, H;          // world size
        public float X0, X1, Y0, Y1;
        public Transform Root;

        public Vector3 P(double x, double y, float lift = 0f) =>
            Origin + new Vector3((float)((x - X0) / (X1 - X0)) * W, (float)((y - Y0) / (Y1 - Y0)) * H, -lift);

        /// <summary>The same point with y clamped into the chart.</summary>
        public Vector3 PC(double x, double y, float lift = 0f) => P(x, Math.Max(Y0, Math.Min(Y1, y)), lift);

        public float XAt(double x) => Origin.x + (float)((x - X0) / (X1 - X0)) * W;
    }

    static readonly Color GrhAxis = new(.55f, .56f, .68f);
    static readonly Color GrhGold = new(1f, .82f, .34f);
    static readonly Color GrhCyan = new(.35f, .91f, .85f);
    static readonly Color GrhBlue = new(.4f, .77f, 1f);
    static readonly Color GrhRed = new(1f, .42f, .35f);
    static readonly Color GrhGreen = new(.49f, 1f, .56f);
    static readonly Color GrhViolet = new(.72f, .58f, 1f);

    /// <summary>A chart whose data box [x0, x1] × [y0, y1] fills w × h world units centred on <paramref name="centre"/>.</summary>
    GrhChart GrhNewChart(Transform parent, string name, Vector3 centre, float w, float h, float x0, float x1, float y0, float y1)
    {
        Transform root = new GameObject(name).transform;
        root.SetParent(parent, false);
        return new GrhChart { Origin = centre - new Vector3(w * .5f, h * .5f, 0f), W = w, H = h, X0 = x0, X1 = x1, Y0 = y0, Y1 = y1, Root = root };
    }

    /// <summary>The frame's left and bottom edges and the line y = 0 (if it is inside), into <paramref name="m"/>.</summary>
    static void GrhAxes(GrhChart c, LiveMesh m, float lw, float alpha = 1f, bool zeroLine = true)
    {
        Color a = new(GrhAxis.r, GrhAxis.g, GrhAxis.b, .8f * alpha);
        m.Seg(c.P(c.X0, c.Y0), c.P(c.X1, c.Y0), a, lw);
        m.Seg(c.P(c.X0, c.Y0), c.P(c.X0, c.Y1), a, lw);
        if (zeroLine && c.Y0 < 0f && c.Y1 > 0f) m.Seg(c.P(c.X0, 0), c.P(c.X1, 0), new Color(1f, 1f, 1f, .55f * alpha), lw * .8f);
    }

    /// <summary>A horizontal band y0 … y1 across the chart: a faint fill and two edges (dashed when <paramref name="dashed"/>).</summary>
    static void GrhBand(GrhChart c, LiveMesh m, double y0, double y1, Color col, float alpha, float lw, bool dashed = true, double xTo = double.NaN)
    {
        if (alpha <= .002f) return;
        double xe = double.IsNaN(xTo) ? c.X1 : Math.Max(c.X0, Math.Min(c.X1, xTo));
        m.Quad(c.P(c.X0, y0, -.05f), c.P(xe, y0, -.05f), c.P(xe, y1, -.05f), c.P(c.X0, y1, -.05f), new Color(col.r, col.g, col.b, .1f * alpha));
        Color e = new(col.r, col.g, col.b, .85f * alpha);
        if (!dashed)
        {
            m.Seg(c.P(c.X0, y0), c.P(xe, y0), e, lw);
            m.Seg(c.P(c.X0, y1), c.P(xe, y1), e, lw);
            return;
        }

        double step = (c.X1 - c.X0) / 60.0;
        for (double x = c.X0; x < xe; x += step)
        {
            double x2 = Math.Min(x + step * .55, xe);
            m.Seg(c.P(x, y0), c.P(x2, y0), e, lw);
            m.Seg(c.P(x, y1), c.P(x2, y1), e, lw);
        }
    }

    /// <summary>A curve through the chart points (x[i], y[i]) for i in [from, to), clamped to the chart, in <paramref name="m"/>.</summary>
    static void GrhCurve(GrhChart c, LiveMesh m, IList<float> xs, Func<int, double> y, int from, int to, Color col, float lw, float lift = .1f,
        double xMax = double.PositiveInfinity)
    {
        Vector3 prev = default;
        bool have = false;
        for (int i = Math.Max(0, from); i < Math.Min(to, xs.Count); i++)
        {
            double x = xs[i];
            if (x > xMax)
            {
                // the last piece up to xMax exactly
                if (have && i > 0)
                {
                    double x0 = xs[i - 1], f = (xMax - x0) / (x - x0);
                    Vector3 end = c.PC(xMax, y(i - 1) + (y(i) - y(i - 1)) * f, lift);
                    m.Seg(prev, end, col, lw);
                }

                break;
            }

            Vector3 p = c.PC(x, y(i), lift);
            if (have) m.Seg(prev, p, col, lw);
            prev = p;
            have = true;
        }
    }

    /// <summary>Tick marks and labels along the bottom at the given x values (text from <paramref name="label"/>).</summary>
    void GrhXTicks(GrhChart c, IEnumerable<double> xs, Func<double, string> label, float labelSize, float tick = 1f)
    {
        foreach (double x in xs)
        {
            if (x < c.X0 - 1e-9 || x > c.X1 + 1e-9) continue;
            ExpLine(c.Root, "tick", .05f, GrhAxis, Factory.NoGlow, new[] { c.P(x, c.Y0), c.P(x, c.Y0) + Vector3.down * tick });
            string t = label(x);
            // a label's em is size × LabelBoost / 10 world units: sit it one em below the tick
            if (!string.IsNullOrEmpty(t)) ExpLabelWide(c.Root, t, c.P(x, c.Y0) + Vector3.down * (tick + .07f * labelSize * LabelBoost), labelSize, GrhAxis);
        }
    }

    /// <summary>Tick marks and labels down the left edge at the given y values.</summary>
    void GrhYTicks(GrhChart c, IEnumerable<double> ys, Func<double, string> label, float labelSize, Color? color = null, float tick = 1f)
    {
        Color col = color ?? GrhAxis;
        foreach (double y in ys)
        {
            if (y < c.Y0 - 1e-9 || y > c.Y1 + 1e-9) continue;
            ExpLine(c.Root, "tick", .05f, GrhAxis, Factory.NoGlow, new[] { c.P(c.X0, y), c.P(c.X0, y) + Vector3.left * tick });
            string t = label(y);
            if (!string.IsNullOrEmpty(t))
                ExpLabelWide(c.Root, t, c.P(c.X0, y) + Vector3.left * (tick + .04f * labelSize * LabelBoost), labelSize, col, TextAlignmentOptions.Right);
        }
    }

    /// <summary>"10⁶"-style labels for powers of ten given as natural logarithms.</summary>
    static string GrhPow10(double lnx)
    {
        int e = (int)Math.Round(lnx / Math.Log(10));
        return e == 0 ? "1" : e == 1 ? "10" : $"10<sup>{e}</sup>";
    }

    static string GrhNum(double v, string fmt = "N0") => v.ToString(fmt, CultureInfo.InvariantCulture).Replace(",", " ");

    /// <summary>The index of the last sample at or below <paramref name="x"/> in an ascending array (−1 if none).</summary>
    static int GrhIndex(IList<float> xs, double x)
    {
        int lo = 0, hi = xs.Count - 1, best = -1;
        while (lo <= hi)
        {
            int mid = (lo + hi) / 2;
            if (xs[mid] <= x)
            {
                best = mid;
                lo = mid + 1;
            }
            else hi = mid - 1;
        }

        return best;
    }

    /// <summary>A sampled series at x, linearly interpolated (clamped at the ends).</summary>
    static double GrhSample(IList<float> xs, Func<int, double> y, double x)
    {
        int i = GrhIndex(xs, x);
        if (i < 0) return y(0);
        if (i >= xs.Count - 1) return y(xs.Count - 1);
        double f = (x - xs[i]) / (xs[i + 1] - xs[i]);
        return y(i) + (y(i + 1) - y(i)) * f;
    }
}
